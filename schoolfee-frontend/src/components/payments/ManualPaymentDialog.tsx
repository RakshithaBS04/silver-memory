import React, { useState, useEffect } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  Grid,
  TextField,
  MenuItem,
  FormControl,
  InputLabel,
  Select,
  Typography,
  Box,
  Alert,
  InputAdornment,
  Divider,
} from '@mui/material';
import { toast } from 'react-toastify';
import Swal from 'sweetalert2';
import api from '../../services/api';
import type { ManualPayment } from '../../types';

interface ManualPaymentDialogProps {
  open: boolean;
  onClose: () => void;
  onSubmit: (payment: ManualPayment) => Promise<void>;
  students: Array<{
    id: number;
    firstName: string;
    lastName: string;
    studentId: string;
    className?: string;
  }>;
}

const ManualPaymentDialog: React.FC<ManualPaymentDialogProps> = ({
  open,
  onClose,
  onSubmit,
  students,
}) => {
  const [payment, setPayment] = useState<ManualPayment>({
    studentId: '' as any,
    feeType: '',
    paymentFrequency: 'Monthly',
    amount: 0,
    paymentMethod: 'Cash',
    paymentMonth: new Date().getMonth() + 1,
    paymentYear: new Date().getFullYear(),
  });
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [feeStructure, setFeeStructure] = useState<any[]>([]);
  const [studentDues, setStudentDues] = useState<any[]>([]);
  const [calculatedAmount, setCalculatedAmount] = useState(0);
  const [dueAmount, setDueAmount] = useState(0);
  const [fineAmount, setFineAmount] = useState(0);

  const currentDate = new Date();
  const isAfter15th = currentDate.getDate() > 15;
  const lateDays = isAfter15th ? currentDate.getDate() - 15 : 0;

  useEffect(() => {
    if (open) {
      // Initialize fee structure immediately
      const fallbackFees = [
        { id: 1, feeTypeName: 'Tuition Fee', amount: 2600 },
        { id: 2, feeTypeName: 'Library Fee', amount: 500 },
        { id: 3, feeTypeName: 'Bus Fee', amount: 1500 }
      ];
      setFeeStructure(fallbackFees);
      
      setPayment({
        studentId: '' as any,
        feeType: '',
        paymentFrequency: 'Monthly',
        amount: 0,
        paymentMethod: 'Cash',
        paymentMonth: currentDate.getMonth() + 1,
        paymentYear: currentDate.getFullYear(),
      });
      setErrors({});
      setCalculatedAmount(0);
      setDueAmount(0);
      setFineAmount(0);
      fetchFeeStructure();
    }
  }, [open]);

  const fetchFeeStructure = async () => {
    try {
      const response = await api.get('/FeeStructure');
      if (response.data?.success && response.data.data?.length > 0) {
        setFeeStructure(response.data.data);
      } else {
        throw new Error('No fee structure data');
      }
    } catch (error) {
      // Always set fallback fees
      const fallbackFees = [
        { id: 1, feeTypeName: 'Tuition Fee', amount: 2600 },
        { id: 2, feeTypeName: 'Library Fee', amount: 500 },
        { id: 3, feeTypeName: 'Bus Fee', amount: 1500 }
      ];
      setFeeStructure(fallbackFees);
    }
  };

  const fetchStudentDues = async (studentId: number) => {
    if (!studentId) return;
    try {
      const response = await api.get(`/Payment/history/${studentId}`);
      if (response.data?.success) {
        const paymentHistory = response.data.data;
        const payments = paymentHistory?.payments || [];
        setStudentDues(payments);
        
        // Find next unpaid month
        const nextMonth = findNextUnpaidMonth(payments);
        setPayment(prev => ({
          ...prev,
          paymentMonth: nextMonth.month,
          paymentYear: nextMonth.year
        }));
        
        calculateDuesAndFines(payments);
        
        // Auto-calculate amount for the next month
        if (payment.feeType) {
          calculateAmountWithFine(payment.feeType, nextMonth.month, nextMonth.year, studentId);
        }
      }
    } catch (error) {
      // Use current month as fallback
      const currentMonth = currentDate.getMonth() + 1;
      const currentYear = currentDate.getFullYear();
      setStudentDues([]);
      setDueAmount(0);
      setFineAmount(0);
      setPayment(prev => ({
        ...prev,
        paymentMonth: currentMonth,
        paymentYear: currentYear
      }));
      
      // Auto-calculate amount for current month
      if (payment.feeType) {
        calculateAmountWithFine(payment.feeType, currentMonth, currentYear, studentId);
      }
    }
  };

  const findNextUnpaidMonth = (payments: any[]) => {
    const currentMonth = currentDate.getMonth() + 1;
    const currentYear = currentDate.getFullYear();
    
    // Academic year months (June to March)
    const academicMonths = [
      { month: 6, year: currentYear },
      { month: 7, year: currentYear },
      { month: 8, year: currentYear },
      { month: 9, year: currentYear },
      { month: 10, year: currentYear },
      { month: 11, year: currentYear },
      { month: 12, year: currentYear },
      { month: 1, year: currentYear + 1 },
      { month: 2, year: currentYear + 1 },
      { month: 3, year: currentYear + 1 },
    ];
    
    // Find first month that doesn't have a paid payment
    for (const monthYear of academicMonths) {
      const hasPaidPayment = payments.some((payment: any) => 
        payment.paymentMonth === monthYear.month &&
        payment.paymentYear === monthYear.year &&
        (payment.status === 'Paid' || payment.status === 2)
      );
      
      if (!hasPaidPayment) {
        return monthYear;
      }
    }
    
    // If all months are paid, return current month
    return { month: currentMonth, year: currentYear };
  };

  const calculateDuesAndFines = (payments: any[]) => {
    const pendingPayments = payments.filter(p => p.status === 'Pending' || p.status === 1 || p.status === 'Overdue' || p.status === 3);
    const totalDue = pendingPayments.reduce((sum, payment) => sum + (payment.totalAmount || 0), 0);
    const totalFine = pendingPayments.reduce((sum, payment) => {
      const dueDate = new Date(payment.dueDate);
      const currentDate = new Date();
      const daysDiff = Math.floor((currentDate.getTime() - dueDate.getTime()) / (1000 * 60 * 60 * 24));
      return sum + (daysDiff > 0 ? daysDiff * 50 : 0);
    }, 0);
    setDueAmount(totalDue);
    setFineAmount(totalFine);
  };

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {};

    if (!payment.studentId || payment.studentId === '' || payment.studentId === 0) {
      newErrors.studentId = 'Please select a student';
    }
    if (!payment.feeType || payment.feeType === '') {
      newErrors.feeType = 'Please select a fee type';
    }
    if (!payment.amount || payment.amount <= 0) {
      newErrors.amount = 'Please enter a valid amount';
    }
    if (payment.paymentMethod === 'Cheque') {
      if (!payment.chequeNumber) {
        newErrors.chequeNumber = 'Cheque number is required';
      }
      if (!payment.bankName) {
        newErrors.bankName = 'Bank name is required';
      }
    }

    // Check for duplicate payments
    if (payment.paymentFrequency === 'Monthly' && payment.feeType && payment.paymentMonth && payment.paymentYear) {
      const isDuplicate = studentDues.some(due => {
        return due.paymentMonth === payment.paymentMonth &&
               due.paymentYear === payment.paymentYear &&
               due.feeType === payment.feeType &&
               (due.status === 'Paid' || due.status === 2);
      });
      
      if (isDuplicate) {
        newErrors.paymentMonth = 'Payment already made for this month and fee type';
      }
      
      const hasPreviousUnpaid = studentDues.some(due => {
        const dueMonth = due.paymentMonth;
        const dueYear = due.paymentYear;
        const dueStatus = due.status;
        
        if (dueYear < payment.paymentYear || (dueYear === payment.paymentYear && dueMonth < payment.paymentMonth)) {
          return dueStatus === 'Pending' || dueStatus === 1 || dueStatus === 'Overdue' || dueStatus === 3;
        }
        return false;
      });
      
      if (hasPreviousUnpaid) {
        newErrors.paymentMonth = 'Please pay previous months fees first';
      }
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async () => {
    console.log('Form submission started', payment);
    if (!validateForm()) {
      console.log('Form validation failed', errors);
      toast.error('Please fix the validation errors');
      return;
    }
    console.log('Form validation passed');

    try {
      const result = await Swal.fire({
        title: 'Confirm Payment',
        html: `
          <div style="text-align: left;">
            <p><strong>Amount:</strong> ₹${payment.amount.toLocaleString()}</p>
            <p><strong>Payment Method:</strong> ${payment.paymentMethod}</p>
          </div>
        `,
        icon: 'question',
        showCancelButton: true,
        confirmButtonColor: '#2196F3',
        cancelButtonColor: '#f44336',
        confirmButtonText: 'Record Payment',
        cancelButtonText: 'Cancel'
      });
      
      console.log('Confirmation result:', result);

      if (!result.isConfirmed) {
        console.log('Payment cancelled by user');
        return;
      }
    } catch (swalError) {
      console.error('SweetAlert error:', swalError);
      const confirmed = window.confirm(`Confirm Payment\n\nAmount: ₹${payment.amount.toLocaleString()}\nPayment Method: ${payment.paymentMethod}\n\nProceed?`);
      if (!confirmed) return;
    }

    setLoading(true);
    try {
      console.log('Calling onSubmit with payment:', payment);
      await onSubmit(payment);
      console.log('Payment submitted successfully');
      
      // Get student details for notification message
      const selectedStudent = students.find(s => s.id === Number(payment.studentId));
      const studentName = selectedStudent ? `${selectedStudent.firstName} ${selectedStudent.lastName}` : 'Student';
      
      await Swal.fire({
        title: 'Payment Recorded Successfully!',
        html: `
          <div style="text-align: left;">
            <p><strong>Payment Details:</strong></p>
            <p>Student: ${studentName}</p>
            <p>Amount: ₹${payment.amount.toLocaleString()}</p>
            <p>Fee Type: ${payment.feeType}</p>
            <p>Payment Method: ${payment.paymentMethod}</p>
            ${payment.paymentFrequency === 'Monthly' ? `<p>Period: ${getMonthName(payment.paymentMonth)} ${payment.paymentYear}</p>` : '<p>Period: Full Academic Year</p>'}
            <br>
            <p><strong>Notifications Sent:</strong></p>
            <p>✓ SMS sent to registered mobile number</p>
            <p>✓ Email sent to registered parent email</p>
            <p>✓ Receipt generated and attached to email</p>
            <p>✓ Receipt available for download in payments section</p>
          </div>
        `,
        icon: 'success',
        confirmButtonColor: '#4CAF50'
      });
      
      // Note: onClose() is called from parent component after successful onSubmit
    } catch (error) {
      console.error('Payment submission failed:', error);
      await Swal.fire({
        title: 'Error!',
        text: `Failed to record payment: ${error instanceof Error ? error.message : 'Unknown error'}`,
        icon: 'error',
        confirmButtonColor: '#f44336'
      });
    } finally {
      setLoading(false);
    }
  };

  const calculateAmount = async (feeType: string, frequency: string, studentId: number) => {
    const feeItem = feeStructure.find(fee => 
      fee.feeTypeName?.toLowerCase() === feeType.toLowerCase()
    );
    
    if (!feeItem) return 0;
    
    let monthlyAmount = feeItem.amount || 0;
    
    // Check bus service enrollment for Bus Fee
    if (feeType.toLowerCase() === 'bus fee') {
      try {
        const studentResponse = await api.get(`/Student/${studentId}`);
        const hasBusService = studentResponse.data?.data?.busService === true;
        if (!hasBusService) {
          monthlyAmount = 0;
        }
      } catch (error) {
        monthlyAmount = 0; // Default to 0 if can't verify bus service
      }
    }
    
    // Check for existing online payments
    const paidItems = JSON.parse(localStorage.getItem('paidItems') || '[]');
    const recentPayments = JSON.parse(localStorage.getItem('recentPayments') || '[]');
    
    if (frequency === 'Monthly') {
      // Find next unpaid month
      const allMonths = [
        { month: 6, year: 2025, dueDate: '2025-06-15' },
        { month: 7, year: 2025, dueDate: '2025-07-15' },
        { month: 8, year: 2025, dueDate: '2025-08-15' },
        { month: 9, year: 2025, dueDate: '2025-09-15' },
        { month: 10, year: 2025, dueDate: '2025-10-15' },
        { month: 11, year: 2025, dueDate: '2025-11-15' },
        { month: 12, year: 2025, dueDate: '2025-12-15' },
        { month: 1, year: 2026, dueDate: '2026-01-15' },
        { month: 2, year: 2026, dueDate: '2026-02-15' },
        { month: 3, year: 2026, dueDate: '2026-03-15' },
      ];
      
      // Find first unpaid month
      const nextUnpaidMonth = allMonths.find(month => 
        !paidItems.some((item: any) => item.month === month.month && item.year === month.year)
      );
      
      if (nextUnpaidMonth) {
        // Calculate fine for this specific month
        const currentDate = new Date();
        const due = new Date(nextUnpaidMonth.dueDate);
        const daysDiff = Math.floor((currentDate.getTime() - due.getTime()) / (1000 * 60 * 60 * 24));
        const monthFine = daysDiff > 0 ? daysDiff * 50 : 0;
        
        return monthlyAmount + monthFine;
      }
      
      return monthlyAmount;
    } else {
      // For yearly payment, check if any monthly payments were made
      if (paidItems.length > 0) {
        return 0; // Cannot do yearly payment after monthly payments
      }
      
      const yearlyAmount = monthlyAmount * 10; // 10 months
      const discountAmount = yearlyAmount * 0.05;
      return yearlyAmount - discountAmount;
    }
  };

  useEffect(() => {
    if (payment.feeType && payment.paymentFrequency && feeStructure.length > 0 && payment.studentId) {
      calculateAmount(payment.feeType, payment.paymentFrequency, payment.studentId).then(amount => {
        setCalculatedAmount(amount);
        setPayment(prev => ({ ...prev, amount }));
      });
    }
  }, [payment.feeType, payment.paymentFrequency, payment.studentId, feeStructure, dueAmount, fineAmount]);

  useEffect(() => {
    if (payment.studentId) {
      fetchStudentDues(payment.studentId);
    }
  }, [payment.studentId]);

  useEffect(() => {
    if (payment.feeType && payment.paymentMonth && payment.paymentYear && payment.studentId && feeStructure.length > 0) {
      calculateAmountWithFine(payment.feeType, payment.paymentMonth, payment.paymentYear, Number(payment.studentId));
    }
  }, [payment.feeType, payment.paymentMonth, payment.paymentYear, payment.studentId, feeStructure]);

  const handleFrequencyChange = (frequency: string) => {
    setPayment(prev => ({ ...prev, paymentFrequency: frequency }));
  };

  const hasMonthlyPayments = () => {
    const paidItems = JSON.parse(localStorage.getItem('paidItems') || '[]');
    const recentPayments = JSON.parse(localStorage.getItem('recentPayments') || '[]');
    return paidItems.length > 0 || recentPayments.length > 0;
  };

  const calculateAmountWithFine = async (feeType: string, month: number, year: number, studentId?: number) => {
    let baseAmount = 0;
    
    if (feeType === 'Bus Fee' && studentId) {
      // Get student details for dynamic bus fee calculation
      try {
        const response = await api.get(`/Student/${studentId}`);
        const student = response.data?.data;
        
        if (student?.usesBusService && student?.distanceFromSchool) {
          const distance = student.distanceFromSchool;
          // Calculate bus fee based on distance
          if (distance < 5) baseAmount = 8000;
          else if (distance <= 10) baseAmount = 15000;
          else if (distance <= 20) baseAmount = 20000;
          else baseAmount = 30000;
        } else {
          baseAmount = 0; // No bus service = no fee
        }
      } catch (error) {
        // Fallback: check if student exists in students list
        const selectedStudent = students.find(s => s.id === studentId);
        if (selectedStudent) {
          baseAmount = 15000; // Default bus fee if API fails
        } else {
          baseAmount = 0;
        }
      }
    } else {
      // Get student's class-specific fee structure
      try {
        const response = await api.get(`/Student/${studentId}`);
        const student = response.data?.data;
        
        if (student?.classSectionId) {
          // Get fee structure for student's class
          const feeResponse = await api.get(`/FeeStructure/by-class-section/${student.classSectionId}`);
          const classFeeStructure = feeResponse.data?.data;
          
          if (classFeeStructure) {
            if (feeType === 'Tuition Fee') {
              baseAmount = classFeeStructure.tuitionFee / 10; // Monthly amount
            } else if (feeType === 'Library Fee') {
              baseAmount = classFeeStructure.libraryFee / 10; // Monthly amount
            }
          } else {
            // Fallback to default fee structure
            const feeItem = feeStructure.find(fee => fee.feeTypeName === feeType);
            baseAmount = feeItem?.amount || 0;
          }
        } else {
          // Fallback to default fee structure
          const feeItem = feeStructure.find(fee => fee.feeTypeName === feeType);
          baseAmount = feeItem?.amount || 0;
        }
      } catch (error) {
        // Fallback based on class 1 monthly fees
        if (feeType === 'Tuition Fee') {
          baseAmount = 25000 / 10; // Monthly amount
        } else if (feeType === 'Library Fee') {
          baseAmount = 2000 / 10; // Monthly amount
        }
      }
    }
    
    const dueDate = new Date(year, month - 1, 15);
    const currentDate = new Date();
    const daysDiff = Math.floor((currentDate.getTime() - dueDate.getTime()) / (1000 * 60 * 60 * 24));
    // Fine only applies to Tuition Fee
    const fine = (daysDiff > 0 && feeType === 'Tuition Fee') ? daysDiff * 50 : 0;
    
    const totalAmount = baseAmount + fine;
    setPayment(prev => ({ ...prev, amount: totalAmount }));
    setCalculatedAmount(totalAmount);
    setFineAmount(fine);
  };

  const handleFeeTypeChange = (feeType: string) => {
    setPayment(prev => ({ ...prev, feeType }));
    
    // Auto-calculate amount based on fee type
    const month = payment.paymentMonth || new Date().getMonth() + 1;
    const year = payment.paymentYear || new Date().getFullYear();
    const studentId = payment.studentId || 1; // Default to student 1 if none selected
    
    calculateAmountWithFine(feeType, month, year, Number(studentId));
  };

  const getMonthName = (monthNumber: number) => {
    const months = [
      'January', 'February', 'March', 'April', 'May', 'June',
      'July', 'August', 'September', 'October', 'November', 'December'
    ];
    return months[monthNumber - 1] || 'Unknown';
  };

  const totalAmount = calculatedAmount;

  return (
    <Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
      <DialogTitle>Record Manual Payment</DialogTitle>
      <DialogContent>
        <Typography variant="body2" color="textSecondary" gutterBottom>
          Record cash or cheque payments received from parents
        </Typography>

        {isAfter15th && payment.paymentFrequency === 'Monthly' && payment.feeType === 'Tuition Fee' && fineAmount > 0 && (
          <Alert severity="warning" sx={{ mb: 2 }}>
            Late fine of ₹{fineAmount} ({lateDays} days × ₹50/day) will be automatically added as payment is after 15th of the month. (Fine applies only to Tuition Fee)
          </Alert>
        )}

        <Grid container spacing={2} sx={{ mt: 1 }}>
          <Grid item xs={12}>
            <FormControl fullWidth error={!!errors.studentId}>
              <InputLabel>Student <span style={{color: 'red'}}>*</span></InputLabel>
              <Select
                value={payment.studentId || ''}
                onChange={(e) => {
                  const studentId = Number(e.target.value);
                  setPayment(prev => ({ ...prev, studentId }));
                  
                  // Fetch student's payment history to find next unpaid month and amount
                  if (studentId > 0) {
                    fetchStudentDues(studentId);
                  }
                }}
                label="Student"
              >
                {students.map((student) => (
                  <MenuItem key={student.id} value={student.id}>
                    {student.firstName} {student.lastName} ({student.studentId})
                    {student.className && ` - ${student.className}`}
                  </MenuItem>
                ))}
              </Select>
              {errors.studentId && (
                <Typography variant="caption" color="error" sx={{ mt: 0.5, ml: 1.5 }}>
                  {errors.studentId}
                </Typography>
              )}
            </FormControl>
          </Grid>

          <Grid item xs={12} sm={6}>
            <FormControl fullWidth>
              <InputLabel>Payment Frequency</InputLabel>
              <Select
                value={payment.paymentFrequency}
                onChange={(e) => handleFrequencyChange(e.target.value)}
                label="Payment Frequency"
              >
                <MenuItem value="Monthly">Monthly Payment</MenuItem>
                <MenuItem value="Yearly" disabled={hasMonthlyPayments()}>
                  Yearly Payment (5% Discount)
                  {hasMonthlyPayments() && ' - Not available after monthly payments'}
                </MenuItem>
              </Select>
            </FormControl>
          </Grid>

          <Grid item xs={12} sm={6}>
            <FormControl fullWidth error={!!errors.feeType}>
              <InputLabel>Fee Type <span style={{color: 'red'}}>*</span></InputLabel>
              <Select
                value={payment.feeType}
                onChange={(e) => {
                  const feeType = e.target.value;
                  setPayment(prev => ({ ...prev, feeType }));
                  
                  // Auto-calculate amount when fee type changes
                  if (payment.studentId && payment.paymentMonth && payment.paymentYear) {
                    calculateAmountWithFine(feeType, payment.paymentMonth, payment.paymentYear, Number(payment.studentId));
                  }
                }}
                label="Fee Type"
              >
                <MenuItem value="Tuition Fee">Tuition Fee</MenuItem>
                <MenuItem value="Library Fee">Library Fee</MenuItem>
                <MenuItem value="Bus Fee">Bus Fee</MenuItem>
              </Select>
              {errors.feeType && (
                <Typography variant="caption" color="error" sx={{ mt: 0.5, ml: 1.5 }}>
                  {errors.feeType}
                </Typography>
              )}
            </FormControl>
          </Grid>

          {payment.paymentFrequency === 'Monthly' && payment.feeType !== 'Bus Fee' && (
            <>
              <Grid item xs={12}>
                <Alert severity="info" sx={{ mb: 1 }}>
                  Next unpaid month: <strong>{getMonthName(payment.paymentMonth || currentDate.getMonth() + 1)} {payment.paymentYear}</strong>
                  {payment.amount > 0 && ` - Amount: ₹${payment.amount.toLocaleString()}`}
                </Alert>
              </Grid>
              <Grid item xs={12} sm={6}>
                <FormControl fullWidth error={!!errors.paymentMonth}>
                  <InputLabel>Payment Month</InputLabel>
                  <Select
                    value={payment.paymentMonth || ''}
                    onChange={(e) => {
                      const month = Number(e.target.value);
                      setPayment({ ...payment, paymentMonth: month });
                      
                      if (payment.feeType && payment.paymentYear && payment.studentId) {
                        calculateAmountWithFine(payment.feeType, month, payment.paymentYear, Number(payment.studentId));
                      }
                    }}
                    label="Payment Month"
                  >
                    {Array.from({ length: 12 }, (_, i) => (
                      <MenuItem key={i + 1} value={i + 1}>
                        {new Date(2024, i).toLocaleString('default', { month: 'long' })}
                      </MenuItem>
                    ))}
                  </Select>
                  {errors.paymentMonth && (
                    <Typography variant="caption" color="error" sx={{ mt: 0.5, ml: 1.5 }}>
                      {errors.paymentMonth}
                    </Typography>
                  )}
                </FormControl>
              </Grid>

              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  type="number"
                  label="Payment Year"
                  value={payment.paymentYear || ''}
                  onChange={(e) => setPayment({ ...payment, paymentYear: Number(e.target.value) })}
                  inputProps={{ min: 2020, max: 2030 }}
                />
              </Grid>
            </>
          )}

          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              type="number"
              label="Amount *"
              value={payment.amount}
              onChange={(e) => setPayment({ ...payment, amount: Number(e.target.value) })}
              error={!!errors.amount}
              helperText={errors.amount}
              InputProps={{
                startAdornment: <InputAdornment position="start">₹</InputAdornment>,
              }}
            />
          </Grid>

          <Grid item xs={12} sm={6}>
            <FormControl fullWidth>
              <InputLabel>Payment Method</InputLabel>
              <Select
                value={payment.paymentMethod}
                onChange={(e) => setPayment({ ...payment, paymentMethod: e.target.value as 'Cash' | 'Cheque' })}
                label="Payment Method"
              >
                <MenuItem value="Cash">Cash</MenuItem>
                <MenuItem value="Cheque">Cheque</MenuItem>
              </Select>
            </FormControl>
          </Grid>

          {payment.paymentMethod === 'Cheque' && (
            <>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label="Cheque Number *"
                  value={payment.chequeNumber || ''}
                  onChange={(e) => setPayment({ ...payment, chequeNumber: e.target.value })}
                  error={!!errors.chequeNumber}
                  helperText={errors.chequeNumber}
                />
              </Grid>

              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  type="date"
                  label="Cheque Date"
                  value={payment.chequeDate || ''}
                  onChange={(e) => setPayment({ ...payment, chequeDate: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                />
              </Grid>

              <Grid item xs={12}>
                <TextField
                  fullWidth
                  label="Bank Name *"
                  value={payment.bankName || ''}
                  onChange={(e) => setPayment({ ...payment, bankName: e.target.value })}
                  error={!!errors.bankName}
                  helperText={errors.bankName}
                />
              </Grid>
            </>
          )}

          <Grid item xs={12}>
            <TextField
              fullWidth
              multiline
              rows={3}
              label="Notes (Optional)"
              value={payment.notes || ''}
              onChange={(e) => setPayment({ ...payment, notes: e.target.value })}
              placeholder="Additional notes about the payment..."
            />
          </Grid>

          {calculatedAmount > 0 && (
            <Grid item xs={12}>
              <Divider sx={{ my: 1 }} />
              <Box>
                <Typography variant="h6" gutterBottom>Payment Summary</Typography>
                {payment.paymentFrequency === 'Monthly' ? (
                  <>
                    <Box display="flex" justifyContent="space-between">
                      <Typography>Current Month Fee:</Typography>
                      <Typography>₹{(calculatedAmount - dueAmount - fineAmount).toLocaleString()}</Typography>
                    </Box>
                    {dueAmount > 0 && (
                      <Box display="flex" justifyContent="space-between" color="warning.main">
                        <Typography>Previous Dues:</Typography>
                        <Typography>₹{dueAmount.toLocaleString()}</Typography>
                      </Box>
                    )}
                    {fineAmount > 0 && (
                      <Box display="flex" justifyContent="space-between" color="error.main">
                        <Typography>Late Fine:</Typography>
                        <Typography>₹{fineAmount.toLocaleString()}</Typography>
                      </Box>
                    )}
                  </>
                ) : (
                  <>
                    <Box display="flex" justifyContent="space-between">
                      <Typography>Full Year Fee:</Typography>
                      <Typography>₹{((calculatedAmount - dueAmount - fineAmount) / 0.95).toLocaleString()}</Typography>
                    </Box>
                    <Box display="flex" justifyContent="space-between" color="success.main">
                      <Typography>Yearly Discount (5%):</Typography>
                      <Typography>-₹{(((calculatedAmount - dueAmount - fineAmount) / 0.95) * 0.05).toLocaleString()}</Typography>
                    </Box>
                    {dueAmount > 0 && (
                      <Box display="flex" justifyContent="space-between" color="warning.main">
                        <Typography>Previous Dues:</Typography>
                        <Typography>₹{dueAmount.toLocaleString()}</Typography>
                      </Box>
                    )}
                  </>
                )}
                <Divider sx={{ my: 1 }} />
                <Box display="flex" justifyContent="space-between">
                  <Typography variant="h6">Total Amount:</Typography>
                  <Typography variant="h6" color="primary">₹{calculatedAmount.toLocaleString()}</Typography>
                </Box>
              </Box>
            </Grid>
          )}
        </Grid>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose} disabled={loading}>
          Cancel
        </Button>
        <Button 
          variant="contained" 
          onClick={handleSubmit}
          disabled={loading || !payment.studentId || payment.studentId === '' || payment.studentId === 0 || !payment.feeType || !payment.amount}
        >
          {loading ? 'Recording...' : 'Record Payment'}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default ManualPaymentDialog;