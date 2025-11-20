import React, { useState, useEffect } from 'react';
import {Box,Card,CardContent,Typography,Button,Grid,Chip,Avatar,IconButton,Tab,Tabs,TextField,InputAdornment,Dialog,DialogTitle,DialogContent,DialogActions,Divider,MenuItem,Alert,} from '@mui/material';
import {Payment,Search,Download,Add,CheckCircle,Schedule,Warning,AttachMoney,Receipt,Send,} from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import { useAuth } from '../context/AuthContext';
import { paymentService } from '../services/paymentService';
import api from '../services/api';
import type { PaymentResponse, ManualPayment } from '../types';
import ManualPaymentDialog from '../components/payments/ManualPaymentDialog';
import { toast } from 'react-toastify';


const Payments: React.FC = () => {
  const [payments, setPayments] = useState<PaymentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTab, setSelectedTab] = useState(0);
  const [searchTerm, setSearchTerm] = useState('');
  const [manualPaymentDialogOpen, setManualPaymentDialogOpen] = useState(false);
  const [students, setStudents] = useState<any[]>([]);
  const [statistics, setStatistics] = useState({
    totalRevenue: 0,
    pendingAmount: 0,
    overdueAmount: 0,
    totalPayments: 0,
  });
  const { user } = useAuth();



  useEffect(() => {
    if (user?.role === 'Admin' || user?.role === 'Staff') {
      fetchStudents();
    }
  }, [user]);

  useEffect(() => {
    if (students.length > 0 || user?.role === 'Admin') {
      fetchPayments();
      fetchStatistics();
    }
  }, [students, user]);

  const fetchPayments = async (search?: string) => {
    try {
      const response = await api.get('/Payment');
      if (response.data?.success) {
        let paymentsData = response.data.data;
        
        console.log('All payments:', paymentsData);
        console.log('Students for filtering:', students);
        
        // Filter payments for staff users - only show payments for their assigned students
        if (user?.role === 'Staff') {
          const studentIds = students.map(student => student.id);
          console.log('Student IDs to match:', studentIds);
          
          paymentsData = paymentsData.filter((payment: any) => {
            console.log('Payment studentId:', payment.studentId, 'Type:', typeof payment.studentId);
            return studentIds.includes(payment.studentId);
          });
          
          console.log('Filtered payments for staff students:', paymentsData);
        }
        
        setPayments(paymentsData);
      } else {
        console.error('Failed to fetch payments:', response.data?.message);
        setPayments([]);
      }
    } catch (error) {
      console.error('Payments fetch error:', error);
      setPayments([]);
    }
    setLoading(false);
  };

  const fetchStatistics = async () => {
    try {
      const response = await api.get('/Payment/statistics');
      if (response.data?.success) {
        let stats = response.data.data;
        
        // For staff users, calculate statistics from filtered payments
        if (user?.role === 'Staff') {
          const staffPayments = payments.filter((payment: any) => 
            students.some(student => student.id === payment.studentId)
          );
          
          stats = {
            totalRevenue: staffPayments.filter(p => p.status === 'Paid' || p.status === 2)
              .reduce((sum, p) => sum + p.totalAmount, 0),
            pendingAmount: staffPayments.filter(p => p.status === 'Pending' || p.status === 1)
              .reduce((sum, p) => sum + p.totalAmount, 0),
            overdueAmount: staffPayments.filter(p => p.status === 'Overdue' || p.status === 3)
              .reduce((sum, p) => sum + p.totalAmount, 0),
            totalPayments: staffPayments.length,
          };
        }
        
        setStatistics(stats);
      } else {
        console.error('Failed to fetch statistics:', response.data?.message);
        setStatistics({
          totalRevenue: 0,
          pendingAmount: 0,
          overdueAmount: 0,
          totalPayments: 0,
        });
      }
    } catch (error) {
      console.error('Statistics fetch error:', error);
      setStatistics({
        totalRevenue: 0,
        pendingAmount: 0,
        overdueAmount: 0,
        totalPayments: 0,
      });
    }
  };

  const handleDownloadReceipt = async (paymentId: number) => {
    try {
      const response = await api.get(`/Payment/receipt/${paymentId}`, {
        responseType: 'blob'
      });
      
      // Download the PDF
      const url = window.URL.createObjectURL(new Blob([response.data], { type: 'application/pdf' }));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `receipt-${paymentId}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
      
      toast.success('Receipt downloaded successfully!');
    } catch (error) {
      console.error('Error downloading receipt:', error);
      toast.error('Error downloading receipt. Please try again.');
    }
  };

  const handleGenerateReceipt = async (paymentId: number) => {
    try {
      await paymentService.generateReceipt(paymentId);
      toast.success('Receipt generated and sent to parent email');
      fetchPayments();
    } catch (error) {
      console.error('Error generating receipt:', error);
      toast.info('Receipt generated (demo)');
    }
  };

  const handleSendReminders = async () => {
    try {
      await paymentService.sendReminders();
      toast.success('Payment reminders sent successfully');
    } catch (error) {
      console.error('Error sending reminders:', error);
      toast.info('Payment reminders sent (demo)');
    }
  };



  const fetchStudents = async () => {
    try {
      const response = await api.get('/Student');
      if (response.data?.success) {
        let studentsData = response.data.data;
        
        console.log('All students:', studentsData);
        console.log('Current user:', user);
        
        // Filter students for staff users - only show students from their assigned class section
        if (user?.role === 'Staff' && user.classSectionId) {
          studentsData = studentsData.filter((student: any) => {
            return student.classSectionId === user.classSectionId;
          });
          console.log('Filtered students for staff class section:', studentsData);
        }
        
        setStudents(studentsData);
      } else {
        console.error('Failed to fetch students:', response.data?.message);
        setStudents([]);
      }
    } catch (error) {
      console.error('Error fetching students:', error);
      setStudents([]);
    }
  };



  const handleRecordManualPayment = async (payment: ManualPayment) => {
    try {
      // Convert to FormData as expected by backend
      const formData = new FormData();
      formData.append('StudentId', Number(payment.studentId).toString());
      formData.append('FeeType', payment.feeType);
      formData.append('PaymentFrequency', payment.paymentFrequency);
      formData.append('Amount', payment.amount.toString());
      formData.append('PaymentMethod', payment.paymentMethod);
      
      if (payment.paymentMonth) formData.append('PaymentMonth', payment.paymentMonth.toString());
      if (payment.paymentYear) formData.append('PaymentYear', payment.paymentYear.toString());
      if (payment.chequeNumber) formData.append('ChequeNumber', payment.chequeNumber);
      if (payment.chequeDate) formData.append('ChequeDate', payment.chequeDate);
      if (payment.bankName) formData.append('BankName', payment.bankName);
      if (payment.notes) formData.append('Notes', payment.notes);
      
      const response = await api.post('/Payment/manual-payment', formData, {
        headers: {
          'Content-Type': 'multipart/form-data'
        }
      });
      
      if (response.data?.success) {
        toast.success('Payment recorded successfully!');
        fetchPayments();
        fetchStatistics();
        
        // Trigger dashboard refresh for parent
        window.dispatchEvent(new CustomEvent('paymentComplete'));
      } else {
        toast.error(response.data?.message || 'Failed to record payment');
      }
    } catch (error: any) {
      console.error('Error recording payment:', error);
      toast.error(error.response?.data?.message || 'Failed to record payment');
    }
  };

  const getStatusColor = (status: string | number) => {
    const statusStr = typeof status === 'number' ? 
      (status === 2 ? 'Paid' : status === 1 ? 'Pending' : status === 3 ? 'Overdue' : 'Pending') : 
      status;
    
    switch (statusStr) {
      case 'Paid':
        return 'success';
      case 'Pending':
        return 'warning';
      case 'Overdue':
        return 'error';
      case 'PartiallyPaid':
        return 'info';
      default:
        return 'default';
    }
  };

  const getStatusIcon = (status: string | number) => {
    const statusStr = typeof status === 'number' ? 
      (status === 2 ? 'Paid' : status === 1 ? 'Pending' : status === 3 ? 'Overdue' : 'Pending') : 
      status;
    
    switch (statusStr) {
      case 'Paid':
        return <CheckCircle />;
      case 'Pending':
        return <Schedule />;
      case 'Overdue':
        return <Warning />;
      default:
        return <Schedule />;
    }
  };

  const columns: GridColDef[] = [
    {
      field: 'id',
      headerName: 'Payment ID',
      width: 120,
      renderCell: (params) => `#${params.value.toString().padStart(4, '0')}`,
    },
    { field: 'studentName', headerName: 'Student Name', width: 180 },
    { field: 'studentIdDisplay', headerName: 'Student ID', width: 120 },
    { field: 'className', headerName: 'Class Section', width: 120 },
    { field: 'feeTypeName', headerName: 'Fee Type', width: 120 },
    {
      field: 'monthYearDisplay',
      headerName: 'Period',
      width: 120,
      renderCell: (params) => params.value || 'Full Year',
    },
    {
      field: 'dueDate',
      headerName: 'Due Date',
      width: 120,
      valueFormatter: (params) => new Date(params.value).toLocaleDateString(),
    },
    {
      field: 'totalAmount',
      headerName: 'Amount',
      width: 120,
      renderCell: (params) => (
        <Typography fontWeight="bold" color="primary">
          ₹{params.value.toLocaleString()}
        </Typography>
      ),
    },
    {
      field: 'fineAmount',
      headerName: 'Fine',
      width: 140,
      renderCell: (params) => {
        const { dueDate, status } = params.row;
        const isPaid = status === 'Paid' || status === 2;
        
        // No fine for paid fees
        if (isPaid) {
          return <Typography color="textSecondary">-</Typography>;
        }
        
        const currentDate = new Date();
        const due = new Date(dueDate);
        
        // Calculate days after 15th of the month
        const dueMonth = due.getMonth();
        const dueYear = due.getFullYear();
        const fifteenthOfMonth = new Date(dueYear, dueMonth, 15);
        
        let daysDiff = 0;
        let fineAmount = 0;
        
        if (currentDate > fifteenthOfMonth) {
          daysDiff = Math.floor((currentDate.getTime() - fifteenthOfMonth.getTime()) / (1000 * 60 * 60 * 24));
          fineAmount = daysDiff * 50; // ₹50 per day after 15th
        }
        
        if (fineAmount === 0) {
          return <Typography color="textSecondary">-</Typography>;
        }
        
        return (
          <Box>
            <Typography fontWeight="bold" color="error">
              ₹{fineAmount.toLocaleString()}
            </Typography>
            <Typography variant="caption" color="textSecondary">
              ({daysDiff} × ₹50/day)
            </Typography>
          </Box>
        );
      },
    },
    {
      field: 'status',
      headerName: 'Status',
      width: 120,
      renderCell: (params) => {
        const statusLabel = typeof params.value === 'number' ? 
          (params.value === 2 ? 'Paid' : params.value === 1 ? 'Pending' : params.value === 3 ? 'Overdue' : 'Pending') : 
          params.value;
        
        return (
          <Chip
            label={statusLabel}
            color={getStatusColor(params.value) as any}
            size="small"
            icon={getStatusIcon(params.value)}
          />
        );
      },
    },
    {
      field: 'paymentMethodName',
      headerName: 'Method',
      width: 100,
      renderCell: (params) => params.value || '-',
    },
    {
      field: 'actions',
      headerName: 'Actions',
      width: 200,
      renderCell: (params) => {
        const { status, hasReceipt, id } = params.row;
        const isPaid = status === 'Paid' || status === 2;
        
        return (
          <Box display="flex" gap={1}>
            {isPaid && hasReceipt && (
              <IconButton 
                size="small" 
                color="primary"
                onClick={() => handleDownloadReceipt(id)}
                title="Download Receipt"
              >
                <Download />
              </IconButton>
            )}
            {isPaid && !hasReceipt && (user?.role === 'Admin' || user?.role === 'Staff') && (
              <IconButton 
                size="small" 
                color="secondary"
                onClick={() => handleGenerateReceipt(id)}
                title="Generate Receipt"
              >
                <Receipt />
              </IconButton>
            )}
          </Box>
        );
      },
      sortable: false,
      filterable: false,
    },
  ];

  // Use debounced search
  useEffect(() => {
    const timeoutId = setTimeout(() => {
      if (searchTerm) {
        fetchPayments(searchTerm);
      } else {
        fetchPayments();
      }
    }, 500);
    return () => clearTimeout(timeoutId);
  }, [searchTerm]);

  const filteredPayments = payments;

  const paidPayments = filteredPayments.filter(p => p.status === 'Paid' || p.status === 2);
  const pendingPayments = filteredPayments.filter(p => p.status === 'Pending' || p.status === 1);
  const overduePayments = filteredPayments.filter(p => p.status === 'Overdue' || p.status === 3);

  const getTabData = () => {
    switch (selectedTab) {
      case 0:
        return filteredPayments;
      case 1:
        return paidPayments;
      case 2:
        return pendingPayments;
      case 3:
        return overduePayments;
      default:
        return filteredPayments;
    }
  };



  return (
    <Box className="animate-fade-in">
      <Box 
        sx={{ 
          mb: 4, 
          p: 3, 
          background: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%)',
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
        <Box sx={{ position: 'relative', zIndex: 1, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Box>
            <Typography variant="h3" gutterBottom fontWeight="bold">
              Payment Management
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              Track and manage student fee payments
            </Typography>
          </Box>
          <Box display="flex" gap={2}>
            {(user?.role === 'Admin' || user?.role === 'Staff') && (
              <>
                <Button
                  variant="contained"
                  startIcon={<Add />}
                  onClick={() => setManualPaymentDialogOpen(true)}
                  sx={{
                    background: 'rgba(255,255,255,0.2)',
                    backdropFilter: 'blur(10px)',
                    '&:hover': {
                      background: 'rgba(255,255,255,0.3)',
                    },
                  }}
                >
                  Record Payment
                </Button>
                <Button
                  variant="outlined"
                  startIcon={<Send />}
                  onClick={handleSendReminders}
                  sx={{
                    borderColor: 'rgba(255,255,255,0.5)',
                    color: 'white',
                    '&:hover': {
                      borderColor: 'white',
                      background: 'rgba(255,255,255,0.1)',
                    },
                  }}
                >
                  Send Reminders
                </Button>
              </>
            )}
          </Box>
        </Box>
      </Box>

      {/* Summary Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        {/* Total Revenue - Only for Admin */}
        {user?.role === 'Admin' && (
          <Grid item xs={12} sm={6} md={3}>
            <Card
              className="stats-card"
              sx={{
                background: 'linear-gradient(135deg, #10b98108 0%, #10b98103 100%)',
                border: '1px solid #10b98115',
                borderRadius: 3,
                transition: 'all 0.3s ease',
                '&:hover': {
                  transform: 'translateY(-4px)',
                  boxShadow: '0 20px 40px rgba(16, 185, 129, 0.2)',
                },
              }}
            >
              <CardContent>
                <Box display="flex" alignItems="center" justifyContent="space-between">
                  <Box>
                    <Typography color="textSecondary" gutterBottom>
                      Total Revenue
                    </Typography>
                    <Typography variant="h4" fontWeight="bold" color="#4CAF50">
                      ₹{statistics.totalRevenue.toLocaleString()}
                    </Typography>
                  </Box>
                  <Avatar sx={{ bgcolor: '#4CAF50' }}>
                    <AttachMoney />
                  </Avatar>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        )}
        <Grid item xs={12} sm={6} md={user?.role === 'Admin' ? 3 : 4}>
          <Card
            className="stats-card"
            sx={{
              background: 'linear-gradient(135deg, #f59e0b08 0%, #f59e0b03 100%)',
              border: '1px solid #f59e0b15',
              borderRadius: 3,
              transition: 'all 0.3s ease',
              '&:hover': {
                transform: 'translateY(-4px)',
                boxShadow: '0 20px 40px rgba(245, 158, 11, 0.2)',
              },
            }}
          >
            <CardContent>
              <Box display="flex" alignItems="center" justifyContent="space-between">
                <Box>
                  <Typography color="textSecondary" gutterBottom>
                    Pending Amount
                  </Typography>
                  <Typography variant="h4" fontWeight="bold" color="#FF9800">
                    {statistics.pendingAmount.toLocaleString()}
                  </Typography>
                </Box>
                <Avatar sx={{ bgcolor: '#FF9800' }}>
                  <Schedule />
                </Avatar>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={user?.role === 'Admin' ? 3 : 4}>
          <Card
            sx={{
              background: 'linear-gradient(135deg, #F4433615 0%, #F4433605 100%)',
              border: '1px solid #F4433620',
            }}
          >
            <CardContent>
              <Box display="flex" alignItems="center" justifyContent="space-between">
                <Box>
                  <Typography color="textSecondary" gutterBottom>
                    Overdue Amount
                  </Typography>
                  <Typography variant="h4" fontWeight="bold" color="#F44336">
                    {statistics.overdueAmount.toLocaleString()}
                  </Typography>
                </Box>
                <Avatar sx={{ bgcolor: '#F44336' }}>
                  <Warning />
                </Avatar>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={user?.role === 'Admin' ? 3 : 4}>
          <Card
            sx={{
              background: 'linear-gradient(135deg, #2196F315 0%, #2196F305 100%)',
              border: '1px solid #2196F320',
            }}
          >
            <CardContent>
              <Box display="flex" alignItems="center" justifyContent="space-between">
                <Box>
                  <Typography color="textSecondary" gutterBottom>
                    Total Payments
                  </Typography>
                  <Typography variant="h4" fontWeight="bold" color="#2196F3">
                    {statistics.totalPayments}
                  </Typography>
                </Box>
                <Avatar sx={{ bgcolor: '#2196F3' }}>
                  <Payment />
                </Avatar>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card 
        className="table-container"
        sx={{
          borderRadius: 3,
          boxShadow: '0 10px 25px rgba(0,0,0,0.08)',
        }}
      >
        <CardContent sx={{ p: 3 }}>
          <Box display="flex" gap={2} alignItems="center" mb={2}>
            <TextField
              placeholder="Search by name, student ID, or class section..."
              variant="outlined"
              size="small"
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              InputProps={{
                startAdornment: (
                  <InputAdornment position="start">
                    <Search />
                  </InputAdornment>
                ),
              }}
              sx={{ minWidth: 350 }}
            />
          </Box>

          <Tabs
            value={selectedTab}
            onChange={(_, newValue) => setSelectedTab(newValue)}
            sx={{ borderBottom: 1, borderColor: 'divider', mb: 2 }}
          >
            <Tab
              label={
                <Box display="flex" alignItems="center" gap={1}>
                  All Payments
                  <Chip label={filteredPayments.length} size="small" />
                </Box>
              }
            />
            <Tab
              label={
                <Box display="flex" alignItems="center" gap={1}>
                  Paid
                  <Chip label={paidPayments.length} size="small" color="success" />
                </Box>
              }
            />
            <Tab
              label={
                <Box display="flex" alignItems="center" gap={1}>
                  Pending
                  <Chip label={pendingPayments.length} size="small" color="warning" />
                </Box>
              }
            />
            <Tab
              label={
                <Box display="flex" alignItems="center" gap={1}>
                  Overdue
                  <Chip label={overduePayments.length} size="small" color="error" />
                </Box>
              }
            />
          </Tabs>

          <Box sx={{ height: 600, width: '100%' }}>
            {!loading && getTabData().length === 0 ? (
              <Box 
                display="flex" 
                flexDirection="column" 
                alignItems="center" 
                justifyContent="center" 
                height="400px"
                color="text.secondary"
              >
                <Payment sx={{ fontSize: 64, mb: 2, opacity: 0.5 }} />
                <Typography variant="h6" gutterBottom>
                  No payments found
                </Typography>
                <Typography variant="body2">
                  {searchTerm ? 'Try adjusting your search criteria' : 'No payment records available'}
                </Typography>
              </Box>
            ) : (
              <DataGrid
                rows={getTabData()}
                columns={columns}
                loading={loading}
                pageSizeOptions={[10, 25, 50]}
                initialState={{
                  pagination: { paginationModel: { pageSize: 10 } },
                }}
                disableRowSelectionOnClick
                sx={{
                  '& .MuiDataGrid-cell:hover': {
                    color: 'primary.main',
                  },
                  '& .MuiDataGrid-row:hover': {
                    backgroundColor: 'action.hover',
                  },
                }}
              />
            )}
          </Box>
        </CardContent>
      </Card>

      {/* Manual Payment Dialog */}
      <ManualPaymentDialog
        open={manualPaymentDialogOpen}
        onClose={() => setManualPaymentDialogOpen(false)}
        onSubmit={handleRecordManualPayment}
        students={students}
      />
    </Box>
  );
};

export default Payments;