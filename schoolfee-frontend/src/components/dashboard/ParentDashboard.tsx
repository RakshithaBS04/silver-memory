import React, { useState, useEffect, useCallback } from 'react';
import {Grid,Card,CardContent,Typography,Box,Avatar,LinearProgress,Chip,List,ListItem,ListItemText,ListItemAvatar,Button,IconButton,} from '@mui/material';
import {School,Payment,DirectionsBus,Warning,CheckCircle,AttachMoney,Person,Download,} from '@mui/icons-material';
import api from '../../services/api';
import { useAuth } from '../../context/AuthContext';

interface ParentDashboardData {
  children: Array<{
    id: number;
    name: string;
    className: string;
    section: string;
    totalFees: number;
    paidAmount: number;
    pendingAmount: number;
    overdueAmount: number;
  }>;
  totalChildren: number;
  totalPendingPayments: number;
  totalOverduePayments: number;
  recentPayments: Array<{
    id: number;
    studentName: string;
    amount: number;
    date: string;
    status: string;
  }>;
}

const ParentDashboard: React.FC = () => {
  const { user } = useAuth();
  const [data, setData] = useState<ParentDashboardData>({
    children: [],
    totalChildren: 0,
    totalPendingPayments: 0,
    totalOverduePayments: 0,
    recentPayments: [],
  });
  const [loading, setLoading] = useState(true);
  const [feeOptions, setFeeOptions] = useState<any>(null);

  const fetchDashboardData = useCallback(async () => {
    if (!user) return;
    
    try {
      const response = await api.get('/Dashboard/consolidated');
      const consolidatedData = response.data?.data;
      
      if (consolidatedData?.parentData) {
        const parentData = consolidatedData.parentData;
        const payments = consolidatedData.payments || [];
        
        // Process children data from parent dashboard
        const processedChildren = parentData.children?.map((child: any) => ({
          id: child.id,
          name: child.name,
          className: child.class,
          section: 'A',
          totalFees: 0,
          paidAmount: child.paidAmount || 0,
          pendingAmount: child.pendingFees || 0,
          overdueAmount: child.hasOverdueFees ? child.pendingFees : 0,
        })) || [];
        
        // Process recent payments - only show paid payments
        const recentPayments = payments
          .filter((p: any) => 
            processedChildren.some(child => child.id === p.studentId) &&
            (p.status === 'Paid' || p.status === 2)
          )
          .sort((a: any, b: any) => new Date(b.paidDate || b.createdAt).getTime() - new Date(a.paidDate || a.createdAt).getTime())
          .slice(0, 5)
          .map((payment: any) => {
            const student = processedChildren.find(child => child.id === payment.studentId);
            return {
              id: payment.id,
              studentName: student?.name || 'Unknown Student',
              amount: payment.amountPaid || payment.totalAmount || 0,
              date: new Date(payment.paidDate || payment.createdAt).toLocaleDateString(),
              status: 'Paid',
              paymentMethod: payment.paymentMethodName || payment.paymentMethod || 'Online',
              receiptNumber: payment.receiptNumber || `RCP${payment.id}`,
              paymentType: payment.feeTypeName || 'Fee Payment',
              monthYear: payment.monthYearDisplay || 'Full Year'
            };
          });
        
        setData({
          children: processedChildren,
          totalChildren: processedChildren.length,
          totalPendingPayments: parentData.pendingPaymentsCount || 0,
          totalOverduePayments: parentData.overduePayments || 0,
          recentPayments,
        });
        
        setFeeOptions({
          totalPendingAmount: parentData.totalPendingFees || 0,
          nextDueDate: parentData.nextDueDate || new Date(Date.now() + 15 * 24 * 60 * 60 * 1000)
        });
      } else {
        // No data available from API
        setData({
          children: [],
          totalChildren: 0,
          totalPendingPayments: 0,
          totalOverduePayments: 0,
          recentPayments: [],
        });
        setFeeOptions({ totalPendingAmount: 0, nextDueDate: null });
      }
    } catch (error) {
      console.error('Parent dashboard data fetch error:', error);
      // No fallback - only show database data
      setData({
        children: [],
        totalChildren: 0,
        totalPendingPayments: 0,
        totalOverduePayments: 0,
        recentPayments: [],
      });
      setFeeOptions({ totalPendingAmount: 0, nextDueDate: null });
    }
    
    setLoading(false);
  }, [user]);

  const handleDownloadReceipt = (receiptNumber: string) => {
    // Create a mock PDF download
    const link = document.createElement('a');
    link.href = '#';
    link.download = `receipt-${receiptNumber}.pdf`;
    alert(`Downloading receipt: ${receiptNumber}`);
  };

  useEffect(() => {
    if (user) {
      fetchDashboardData();
    }
    
    // Refresh data when payments are completed
    const handlePaymentComplete = () => {
      if (user) {
        fetchDashboardData();
      }
    };
    
    window.addEventListener('paymentComplete', handlePaymentComplete);
    
    return () => {
      window.removeEventListener('paymentComplete', handlePaymentComplete);
    };
  }, [user, fetchDashboardData]);





  const StatCard = ({ title, value, icon, color, subtitle }: any) => (
    <Card
      className="stats-card"
      sx={{
        height: '100%',
        background: `linear-gradient(135deg, ${color}08 0%, ${color}03 100%)`,
        border: `1px solid ${color}15`,
        borderRadius: 3,
        position: 'relative',
        overflow: 'hidden',
        transition: 'all 0.3s cubic-bezier(0.4, 0, 0.2, 1)',
        '&:hover': {
          transform: 'translateY(-8px) scale(1.02)',
          boxShadow: `0 20px 40px ${color}20`,
        },
        '&::before': {
          content: '""',
          position: 'absolute',
          top: 0,
          left: 0,
          right: 0,
          height: '4px',
          background: `linear-gradient(90deg, ${color}, ${color}80)`,
        },
      }}
    >
      <CardContent sx={{ p: 3 }}>
        <Box display="flex" alignItems="center" justifyContent="space-between">
          <Box sx={{ flex: 1 }}>
            <Typography 
              variant="subtitle1" 
              color="text.secondary" 
              gutterBottom 
              fontWeight={600}
              sx={{ textTransform: 'uppercase', letterSpacing: 0.5, fontSize: '0.8rem' }}
            >
              {title}
            </Typography>
            <Typography 
              variant="h3" 
              component="h2" 
              fontWeight="bold" 
              color={color}
              sx={{ mb: 1, lineHeight: 1.2 }}
            >
              {loading ? (
                <Box sx={{ width: '100px', mt: 1 }}>
                  <LinearProgress sx={{ borderRadius: 2, height: 6 }} />
                </Box>
              ) : (
                value
              )}
            </Typography>
            {subtitle && (
              <Typography 
                variant="body2" 
                color="text.secondary" 
                sx={{ fontWeight: 500, opacity: 0.8 }}
              >
                {subtitle}
              </Typography>
            )}
          </Box>
          <Box
            sx={{
              background: `linear-gradient(135deg, ${color} 0%, ${color}CC 100%)`,
              borderRadius: '50%',
              p: 2,
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              boxShadow: `0 8px 24px ${color}30`,
            }}
          >
            <Box sx={{ color: 'white', fontSize: '2rem' }}>
              {icon}
            </Box>
          </Box>
        </Box>
      </CardContent>
    </Card>
  );

  return (
    <Box className="animate-fade-in">


      {/* Fee Payment Portal Header */}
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
          <Typography variant="h4" gutterBottom fontWeight="bold">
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

      {/* Stats Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.1s' }}>
            <StatCard
              title="My Children"
              value={data.totalChildren}
              icon={<School />}
              color="#1e3a8a"
              subtitle="Enrolled students"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.2s' }}>
            <StatCard
              title="Pending Payments"
              value={data.totalPendingPayments}
              icon={<Payment />}
              color="#f59e0b"
              subtitle="Awaiting payment"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.3s' }}>
            <StatCard
              title="Overdue Payments"
              value={data.totalOverduePayments}
              icon={<Warning />}
              color="#ef4444"
              subtitle="Requires attention"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.4s' }}>
            <StatCard
              title="Total Paid"
              value={`₹${data.children.reduce((sum, child) => sum + child.paidAmount, 0).toLocaleString()}`}
              icon={<AttachMoney />}
              color="#10b981"
              subtitle="This academic year"
            />
          </Box>
        </Grid>
      </Grid>

      <Grid container spacing={3}>
        <Grid item xs={12} md={8}>
          <Card 
            sx={{
              borderRadius: 3,
              background: 'linear-gradient(135deg, #ffffff 0%, #f8fafc 100%)',
              border: '1px solid rgba(0,0,0,0.05)',
              boxShadow: '0 10px 25px rgba(0,0,0,0.08)',
            }}
          >
            <CardContent sx={{ p: 3 }}>
              <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
                <Box
                  sx={{
                    background: 'linear-gradient(135deg, #10b981 0%, #059669 100%)',
                    borderRadius: '50%',
                    p: 1.5,
                    mr: 2,
                  }}
                >
                  <School sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  My Children - Fee Status
                </Typography>
              </Box>
              {data.children?.map((child) => {
                return (
                  <Card key={child.id} variant="outlined" sx={{ mb: 2 }}>
                    <CardContent>
                      <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                        <Box display="flex" alignItems="center" gap={2}>
                          <Avatar sx={{ bgcolor: 'primary.main' }}>
                            <Person />
                          </Avatar>
                          <Box>
                            <Typography variant="h6" fontWeight="bold">
                              {child.name}
                            </Typography>
                            <Typography variant="body2" color="textSecondary">
                              Class {child.className} - Section {child.section}
                            </Typography>
                          </Box>
                        </Box>
                        <Box textAlign="right">
                          <Typography variant="h6" color="primary">
                            ₹{child.pendingAmount.toLocaleString()}
                          </Typography>
                          <Typography variant="body2" color="textSecondary">
                            Pending Amount
                          </Typography>
                        </Box>
                      </Box>
                      
                      {/* Payment Status and Options */}
                      <Box mb={2}>
                        {child.pendingAmount === 0 ? (
                          <Box p={2} bgcolor="success.50" borderRadius={1}>
                            <Typography variant="subtitle2" color="success.main" fontWeight="bold">
                              ✅ All Fees Paid
                            </Typography>
                            <Typography variant="body2" color="textSecondary">
                              No pending payments for this academic year
                            </Typography>
                          </Box>
                        ) : (
                          <Box>
                            {/* Payment Summary */}
                            <Box p={2} bgcolor="info.50" borderRadius={1} mb={2}>
                              <Typography variant="subtitle1" fontWeight="bold" color="primary.main" mb={1}>
                                Payment Summary
                              </Typography>
                              <Box display="flex" justifyContent="space-between" mb={1}>
                                <Typography variant="body2">Total Pending:</Typography>
                                <Typography variant="body2" fontWeight="bold" color="error.main">
                                  ₹{child.pendingAmount.toLocaleString()}
                                </Typography>
                              </Box>
                              <Box display="flex" justifyContent="space-between">
                                <Typography variant="body2">Next Due Date:</Typography>
                                <Typography variant="body2" fontWeight="bold">
                                  {feeOptions?.nextDueDate ? new Date(feeOptions.nextDueDate).toLocaleDateString() : 'N/A'}
                                </Typography>
                              </Box>
                            </Box>

                            {/* Payment Method Options */}
                            <Box p={2} bgcolor="grey.50" borderRadius={1} mb={2}>
                              <Typography variant="subtitle1" fontWeight="bold" mb={2}>
                                Payment Options
                              </Typography>
                              <Box display="flex" flexDirection="column" gap={1}>
                                <Button 
                                  variant="contained" 
                                  fullWidth 
                                  sx={{ textTransform: 'none' }}
                                  href="/payment-portal"
                                >
                                  💳 Pay Now - ₹{child.pendingAmount.toLocaleString()}
                                </Button>
                              </Box>
                            </Box>
                          </Box>
                        )}
                      </Box>
                      
                      <Box display="flex" gap={2} flexWrap="wrap">
                        <Chip
                          label={`Paid: ₹${child.paidAmount.toLocaleString()}`}
                          color="success"
                          size="small"
                        />
                        <Chip
                          label={`Pending: ₹${child.pendingAmount.toLocaleString()}`}
                          color={child.pendingAmount > 0 ? "warning" : "default"}
                          size="small"
                        />
                      </Box>
                      <Box mt={2}>
                        {(() => {
                          const totalFees = child.paidAmount + child.pendingAmount;
                          const paidPercentage = totalFees > 0 ? (child.paidAmount / totalFees) * 100 : 0;
                          return (
                            <>
                              <LinearProgress
                                variant="determinate"
                                value={paidPercentage}
                                sx={{ height: 8, borderRadius: 4 }}
                              />
                              <Typography variant="body2" color="textSecondary" sx={{ mt: 1 }}>
                                {paidPercentage.toFixed(0)}% paid
                                {child.pendingAmount > 0 ? ' - Payment pending' : ' - All fees paid'}
                              </Typography>
                            </>
                          );
                        })()}
                      </Box>
                    </CardContent>
                  </Card>
                );
              })}
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} md={4}>
          <Card 
            sx={{ 
              height: '400px',
              borderRadius: 3,
              background: 'linear-gradient(135deg, #ffffff 0%, #f8fafc 100%)',
              border: '1px solid rgba(0,0,0,0.05)',
              boxShadow: '0 10px 25px rgba(0,0,0,0.08)',
            }}
          >
            <CardContent sx={{ p: 3 }}>
              <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
                <Box
                  sx={{
                    background: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%)',
                    borderRadius: '50%',
                    p: 1.5,
                    mr: 2,
                  }}
                >
                  <Payment sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  Recent Payments
                </Typography>
              </Box>
              <List sx={{ maxHeight: '300px', overflow: 'auto' }}>
                {data.recentPayments?.map((payment: any) => (
                  <ListItem key={payment.id} sx={{ px: 0 }}>
                    <ListItemAvatar>
                      <Avatar sx={{ bgcolor: '#4CAF50' }}>
                        <CheckCircle />
                      </Avatar>
                    </ListItemAvatar>
                    <ListItemText
                      primary={
                        <Box display="flex" justifyContent="space-between" alignItems="center">
                          <Box>
                            <Typography variant="subtitle2" fontWeight="bold">
                              ₹{payment.amount.toLocaleString()}
                            </Typography>
                            <Chip 
                              label={payment.paymentMethod || 'Online'} 
                              size="small" 
                              color="primary" 
                              sx={{ fontSize: '0.7rem', height: '18px' }}
                            />
                          </Box>
                          <IconButton 
                            size="small" 
                            color="primary"
                            onClick={() => handleDownloadReceipt(payment.receiptNumber)}
                            title="Download Receipt"
                          >
                            <Download sx={{ fontSize: 16 }} />
                          </IconButton>
                        </Box>
                      }
                      secondary={
                        <>
                          <Typography variant="body2" color="textSecondary" component="span" display="block">
                            {payment.studentName} - {payment.date}
                          </Typography>
                          <Typography variant="caption" color="textSecondary" component="span" display="block">
                            {payment.paymentType} ({payment.monthYear}) • Receipt: {payment.receiptNumber}
                          </Typography>
                        </>
                      }
                    />
                  </ListItem>
                ))}
              </List>
              <Button variant="outlined" fullWidth sx={{ mt: 2 }}>
                View All Payments
              </Button>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {/* Footer */}
      <Box 
        sx={{ 
          mt: 4, 
          p: 2, 
          textAlign: 'center',
          borderTop: '1px solid rgba(0,0,0,0.1)',
          color: 'text.secondary'
        }}
      >
        <Typography variant="body2">
          © 2024 FeeMaster 360
        </Typography>
      </Box>
    </Box>
  );
};

export default ParentDashboard;