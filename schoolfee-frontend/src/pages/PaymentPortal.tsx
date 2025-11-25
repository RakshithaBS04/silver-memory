import React, { useState, useEffect } from 'react';
import {
  Box,
  Card,
  CardContent,
  Typography,
  Button,
  Grid,
  Chip,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Divider,
  Alert,
  CircularProgress,
} from '@mui/material';
import {
  CreditCard,
  AccountBalance,
  Download,
} from '@mui/icons-material';
import { useAuth } from '../context/AuthContext';
import { paymentService } from '../services/paymentService';
import api from '../services/api';
import type { FeeSelection, PaymentItem, OnlinePayment } from '../types';
import Swal from 'sweetalert2';

const PaymentPortal: React.FC = () => {
  const [feeOptions, setFeeOptions] = useState<FeeSelection | null>(null);
  const [loading, setLoading] = useState(true);
  const [paymentDialog, setPaymentDialog] = useState(false);
  const [selectedItems, setSelectedItems] = useState<PaymentItem[]>([]);
  const [processing, setProcessing] = useState(false);
  const [paymentHistory, setPaymentHistory] = useState<any[]>([]);
  const { user } = useAuth();

  useEffect(() => {
    if (user?.role === 'Parent') {
      fetchFeeOptions();
    }
  }, [user]);

  const fetchPaymentHistory = async (studentId: number) => {
    try {
      const response = await api.get(`/Payment/history/${studentId}`);
      if (response.data?.success) {
        setPaymentHistory(response.data.data.payments || []);
      }
    } catch (error) {
      console.error('Error fetching payment history:', error);
      setPaymentHistory([]);
    }
  };

  const handleDownloadReceipt = async (paymentId: number) => {
    try {
      const response = await api.get(`/Payment/receipt/${paymentId}`, {
        responseType: 'blob'
      });
      
      const url = window.URL.createObjectURL(new Blob([response.data], { type: 'application/pdf' }));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `receipt-${paymentId}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (error) {
      console.error('Error downloading receipt:', error);
    }
  };

  const fetchFeeOptions = async () => {
    try {
      // Use consolidated payment portal endpoint
      const response = await api.get('/Payment/payment-portal');
      
      if (response.data?.success) {
        const data = response.data.data;

        
        if (data.students?.length > 0 && data.feeOptions) {
          setFeeOptions(data.feeOptions);
          // Fetch payment history
          fetchPaymentHistory(data.students[0].id);
        } else if (data.students?.length > 0) {
          // If we have students but no fee options, try individual call
          const student = data.students[0];
          const feeResponse = await paymentService.getFeeOptions(student.id);
          
          if (feeResponse.data?.success) {
            setFeeOptions(feeResponse.data.data);
            fetchPaymentHistory(student.id);
          } else {
            setFeeOptions(null);
          }
        } else {
          setFeeOptions(null);
        }
      } else {
        // Fallback to individual API calls
        const studentsRes = await api.get('/Student/by-parent');
        
        if (!studentsRes.data?.success || !studentsRes.data.data.length) {
          setFeeOptions(null);
          setLoading(false);
          return;
        }
        
        const student = studentsRes.data.data[0];
        const feeResponse = await paymentService.getFeeOptions(student.id);
        
        if (feeResponse.data?.success) {
          setFeeOptions(feeResponse.data.data);
          fetchPaymentHistory(student.id);
        } else {
          setFeeOptions(null);
        }
      }
    } catch (error) {
      console.error('Fee options fetch error:', error);
      setFeeOptions(null);
    }
    setLoading(false);
  };

  const getTotalAmount = () => {
    return selectedItems.reduce((sum, item) => sum + item.amount + item.fineAmount, 0);
  };

  const handleProceedToPayment = () => {
    if (selectedItems.length === 0) return;
    setPaymentDialog(true);
  };

  const handleConfirmPayment = async () => {
    if (!feeOptions || selectedItems.length === 0) return;
    
    setProcessing(true);
    
    try {
      const paymentData: OnlinePayment = {
        studentId: feeOptions.studentId,
        paymentItems: selectedItems,
        notes: 'Online payment from parent portal'
      };

      const response = await paymentService.initiateOnlinePayment(paymentData);
      
      if (response.data?.success) {
        const { paymentId, receiptNumber, transactionId } = response.data.data;
        
        setPaymentDialog(false);
        setProcessing(false);
        
        const result = await Swal.fire({
          title: 'Payment Successful!',
          html: `
            <div style="text-align: center;">
              <p><strong>Payment completed successfully</strong></p>
              <p>Amount Paid: <strong>₹${getTotalAmount().toLocaleString()}</strong></p>
              <p>Receipt Number: <strong>${receiptNumber}</strong></p>
              <p>Transaction ID: <strong>${transactionId}</strong></p>
              <hr>
              <p>📧 Receipt ${response.data.data.emailSent ? 'sent' : 'failed to send'} to your email</p>
              <p>📱 SMS ${response.data.data.smsSent ? 'sent' : 'failed to send'} to your mobile</p>
            </div>
          `,
          icon: 'success',
          confirmButtonColor: '#4CAF50',
          confirmButtonText: 'Download Receipt',
          showCancelButton: true,
          cancelButtonText: 'Close'
        });
        
        if (result.isConfirmed) {
          try {
            const receiptResponse = await paymentService.downloadReceipt(paymentId);
            const url = window.URL.createObjectURL(new Blob([receiptResponse.data], { type: 'application/pdf' }));
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', `Receipt_${receiptNumber}.pdf`);
            document.body.appendChild(link);
            link.click();
            link.remove();
            window.URL.revokeObjectURL(url);
          } catch (error) {
            console.error('Receipt download failed:', error);
          }
        }
        
        setSelectedItems([]);
        await fetchFeeOptions();
        
        // Refresh payment history
        if (feeOptions?.studentId) {
          await fetchPaymentHistory(feeOptions.studentId);
        }
        
        // Notify other components (like admin payment list) to refresh
        window.dispatchEvent(new CustomEvent('paymentComplete'));
        
      } else {
        throw new Error(response.data?.message || 'Payment processing failed');
      }
    } catch (error: any) {
      setProcessing(false);
      setPaymentDialog(false);
      
      await Swal.fire({
        title: 'Payment Failed',
        text: error.message || 'Payment failed. Please try again.',
        icon: 'error',
        confirmButtonColor: '#f44336'
      });
    }
  };

  if (loading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="400px">
        <CircularProgress />
      </Box>
    );
  }

  if (!feeOptions) {
    return (
      <Box>
        <Alert severity="warning">
          No student record found for your account or no pending fees available. Please contact the school administration if you believe this is an error.
        </Alert>
        <Box sx={{ mt: 2, p: 2, bgcolor: 'grey.100', borderRadius: 1 }}>
          <Typography variant="body2" color="textSecondary">
            Debug: Check browser console for API response details
          </Typography>
        </Box>
      </Box>
    );
  }

  return (
    <Box className="animate-fade-in">
      {/* Header Section */}
      <Box 
        sx={{ 
          mb: 4, 
          p: 3, 
          background: 'linear-gradient(135deg, #10b981 0%, #059669 100%)',
          borderRadius: 3,
          color: 'white',
          position: 'relative',
          overflow: 'hidden',
          '&::before': {
            content: '""',
            position: 'absolute',
            top: 0,
            right: 0,
            width: '200px',
            height: '200px',
            background: 'radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%)',
            borderRadius: '50%',
            transform: 'translate(50%, -50%)',
          },
        }}
      >
        <Box sx={{ position: 'relative', zIndex: 1 }}>
          <Typography variant="h3" gutterBottom fontWeight="bold">
            Fee Payment Portal
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Secure online payment system for school fees
          </Typography>
          <Typography variant="body1" sx={{ mt: 1, opacity: 0.8 }}>
            Pay monthly or full year fees with instant confirmation
          </Typography>
        </Box>
      </Box>

      {/* Student Info */}
      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Grid container spacing={2}>
            <Grid item xs={12} md={6}>
              <Typography variant="h6" gutterBottom>Student Information</Typography>
              <Typography><strong>Name:</strong> {feeOptions.studentName}</Typography>
              <Typography><strong>Class:</strong> {feeOptions.className}</Typography>
            </Grid>
            <Grid item xs={12} md={6}>
              <Typography variant="h6" gutterBottom>Payment Summary</Typography>
              <Typography><strong>Total Pending:</strong> ₹{feeOptions.totalPendingAmount.toLocaleString()}</Typography>
              <Typography><strong>Next Due Date:</strong> {new Date(feeOptions.nextDueDate).toLocaleDateString()}</Typography>
            </Grid>
          </Grid>
        </CardContent>
      </Card>

      {/* Fee Selection */}
      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography variant="h6" gutterBottom>Select Fees to Pay</Typography>
          
          {feeOptions.availableFees.filter(fee => fee.pendingMonths.length > 0 || fee.allowsFullPayment).map((fee) => (
            <Box key={fee.feeType} sx={{ mb: 3, p: 2, border: '1px solid #e0e0e0', borderRadius: 2 }}>
              <Typography variant="h6" gutterBottom>{fee.feeTypeName}</Typography>
              
              {/* Monthly Payment Option */}
              {fee.allowsMonthlyPayment && fee.pendingMonths.length > 0 && (
                <Box sx={{ mb: 2 }}>
                  <Typography variant="subtitle1" gutterBottom>Monthly Payments</Typography>
                  <Grid container spacing={1}>
                    {fee.pendingMonths.map((month) => (
                      <Grid item xs={6} sm={4} md={3} key={`${month.month}-${month.year}`}>
                        <Card 
                          sx={{ 
                            cursor: 'pointer',
                            border: selectedItems.some(item => 
                              item.feeType === fee.feeType && 
                              item.month === month.month && 
                              item.year === month.year
                            ) ? '2px solid #4CAF50' : '1px solid #e0e0e0',
                            '&:hover': { boxShadow: 2 }
                          }}
                          onClick={() => {
                            const isSelected = selectedItems.some(item => 
                              item.feeType === fee.feeType && 
                              item.month === month.month && 
                              item.year === month.year
                            );
                            
                            if (isSelected) {
                              setSelectedItems(prev => prev.filter(item => 
                                !(item.feeType === fee.feeType && 
                                  item.month === month.month && 
                                  item.year === month.year)
                              ));
                            } else {
                              setSelectedItems(prev => [...prev, {
                                feeType: fee.feeType,
                                paymentFrequency: 'Monthly',
                                month: month.month,
                                year: month.year,
                                amount: month.amount,
                                fineAmount: month.fineAmount
                              }]);
                            }
                          }}
                        >
                          <CardContent sx={{ p: 1.5 }}>
                            <Typography variant="body2" fontWeight="bold">
                              {month.monthName} {month.year}
                            </Typography>
                            <Typography variant="body2" color="primary">
                              ₹{month.amount.toLocaleString()}
                            </Typography>
                            {month.fineAmount > 0 && (
                              <Typography variant="caption" color="error">
                                +₹{month.fineAmount} fine
                              </Typography>
                            )}
                            <Typography variant="caption" display="block">
                              Total: ₹{month.totalAmount.toLocaleString()}
                            </Typography>
                            {month.isOverdue && (
                              <Chip label="Overdue" size="small" color="error" sx={{ mt: 0.5 }} />
                            )}
                          </CardContent>
                        </Card>
                      </Grid>
                    ))}
                  </Grid>
                </Box>
              )}
              
              {/* Yearly Payment Option */}
              {fee.allowsFullPayment && fee.fullYearAmount > 0 && (
                <Box>
                  <Typography variant="subtitle1" gutterBottom>Full Year Payment (5% Discount)</Typography>
                  <Card 
                    sx={{ 
                      cursor: 'pointer',
                      border: selectedItems.some(item => 
                        item.feeType === fee.feeType && 
                        item.paymentFrequency === 'Yearly'
                      ) ? '2px solid #4CAF50' : '1px solid #e0e0e0',
                      '&:hover': { boxShadow: 2 },
                      maxWidth: 300
                    }}
                    onClick={() => {
                      const isSelected = selectedItems.some(item => 
                        item.feeType === fee.feeType && 
                        item.paymentFrequency === 'Yearly'
                      );
                      
                      if (isSelected) {
                        setSelectedItems(prev => prev.filter(item => 
                          !(item.feeType === fee.feeType && 
                            item.paymentFrequency === 'Yearly')
                        ));
                      } else {
                        setSelectedItems(prev => [
                          ...prev.filter(item => item.feeType !== fee.feeType),
                          {
                            feeType: fee.feeType,
                            paymentFrequency: 'Yearly',
                            amount: fee.fullYearAmount,
                            fineAmount: 0
                          }
                        ]);
                      }
                    }}
                  >
                    <CardContent>
                      <Typography variant="h6" color="success.main">
                        ₹{fee.fullYearAmount.toLocaleString()}
                      </Typography>
                      <Typography variant="body2" color="textSecondary">
                        Original: ₹{(fee.fullYearAmount / 0.95).toLocaleString()}
                      </Typography>
                      <Typography variant="body2" color="success.main">
                        You save: ₹{((fee.fullYearAmount / 0.95) - fee.fullYearAmount).toLocaleString()}
                      </Typography>
                      <Chip label="5% Discount" size="small" color="success" sx={{ mt: 1 }} />
                    </CardContent>
                  </Card>
                </Box>
              )}
              
              {!fee.allowsFullPayment && fee.fullYearAmount === 0 && (
                <Alert severity="info" sx={{ mt: 1 }}>
                  Yearly payment not available after monthly payments have been made.
                </Alert>
              )}
            </Box>
          ))}
          
          {/* Payment Summary */}
          {selectedItems.length > 0 && (
            <Box sx={{ mt: 3, p: 2, bgcolor: 'grey.50', borderRadius: 2 }}>
              <Typography variant="h6" gutterBottom>Payment Summary</Typography>
              {selectedItems.map((item, index) => (
                <Box key={index} display="flex" justifyContent="space-between" sx={{ mb: 1 }}>
                  <Typography>
                    {item.feeType} {item.paymentFrequency === 'Monthly' ? `(${item.month}/${item.year})` : '(Full Year)'}
                  </Typography>
                  <Typography fontWeight="bold">
                    ₹{(item.amount + item.fineAmount).toLocaleString()}
                  </Typography>
                </Box>
              ))}
              <Divider sx={{ my: 1 }} />
              <Box display="flex" justifyContent="space-between">
                <Typography variant="h6">Total Amount:</Typography>
                <Typography variant="h6" color="primary">
                  ₹{getTotalAmount().toLocaleString()}
                </Typography>
              </Box>
              
              <Button
                variant="contained"
                size="large"
                fullWidth
                sx={{ mt: 2 }}
                onClick={handleProceedToPayment}
                disabled={selectedItems.length === 0}
                startIcon={<CreditCard />}
              >
                Proceed to Payment
              </Button>
            </Box>
          )}
        </CardContent>
      </Card>

      {/* Payment History */}
      {paymentHistory.length > 0 && (
        <Card sx={{ mb: 3 }}>
          <CardContent>
            <Typography variant="h6" gutterBottom>Payment History</Typography>
            <Grid container spacing={2}>
              {paymentHistory.filter(payment => payment.status === 'Paid' || payment.status === 2).map((payment, index) => (
                <Grid item xs={12} sm={6} md={4} key={index}>
                  <Card variant="outlined" sx={{ p: 2 }}>
                    <Box display="flex" justifyContent="space-between" alignItems="flex-start" mb={1}>
                      <Box flex={1}>
                        <Typography variant="subtitle2" fontWeight="bold">
                          {payment.feeTypeName}
                        </Typography>
                        <Typography variant="body2" color="textSecondary">
                          {payment.monthYearDisplay || 'Full Year'}
                        </Typography>
                      </Box>
                      <Button
                        size="small"
                        variant="outlined"
                        startIcon={<Download />}
                        onClick={() => handleDownloadReceipt(payment.id)}
                        sx={{ minWidth: 'auto', px: 1 }}
                      >
                        Receipt
                      </Button>
                    </Box>
                    <Typography variant="h6" color="success.main">
                      ₹{payment.amountPaid?.toLocaleString() || payment.totalAmount?.toLocaleString()}
                    </Typography>
                    <Typography variant="caption" color="textSecondary" display="block">
                      Paid on: {new Date(payment.paidDate || payment.createdAt).toLocaleDateString()}
                    </Typography>
                    <Box sx={{ mt: 1 }}>
                      <Chip label="Paid" color="success" size="small" />
                      {payment.paymentMethodName && (
                        <Chip label={payment.paymentMethodName} size="small" sx={{ ml: 1 }} />
                      )}
                    </Box>
                  </Card>
                </Grid>
              ))}
            </Grid>
          </CardContent>
        </Card>
      )}
      
      {/* Payment Dialog */}
      <Dialog open={paymentDialog} onClose={() => setPaymentDialog(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Confirm Payment</DialogTitle>
        <DialogContent>
          <Typography gutterBottom>Please confirm your payment details:</Typography>
          
          {selectedItems.map((item, index) => (
            <Box key={index} sx={{ mb: 2, p: 2, border: '1px solid #e0e0e0', borderRadius: 1 }}>
              <Typography variant="subtitle1" fontWeight="bold">
                {item.feeType} Fee {item.paymentFrequency === 'Monthly' ? `- ${item.month}/${item.year}` : '- Full Year'}
              </Typography>
              <Typography>Amount: ₹{item.amount.toLocaleString()}</Typography>
              {item.fineAmount > 0 && (
                <Typography color="error">Fine: ₹{item.fineAmount.toLocaleString()}</Typography>
              )}
              <Typography fontWeight="bold">Total: ₹{(item.amount + item.fineAmount).toLocaleString()}</Typography>
            </Box>
          ))}
          
          <Box sx={{ mt: 2, p: 2, bgcolor: 'primary.light', borderRadius: 1 }}>
            <Typography variant="h6" color="white">
              Grand Total: ₹{getTotalAmount().toLocaleString()}
            </Typography>
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setPaymentDialog(false)} disabled={processing}>
            Cancel
          </Button>
          <Button 
            variant="contained" 
            onClick={handleConfirmPayment}
            disabled={processing}
            startIcon={processing ? <CircularProgress size={20} /> : <AccountBalance />}
          >
            {processing ? 'Processing...' : 'Confirm Payment'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default PaymentPortal;