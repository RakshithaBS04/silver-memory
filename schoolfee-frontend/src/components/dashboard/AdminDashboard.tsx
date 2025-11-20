import React, { useState, useEffect } from 'react';
import {Grid,Card,CardContent,Typography,Box,Avatar,LinearProgress,Chip,Paper,List,ListItem,ListItemText,ListItemAvatar,Divider,} from '@mui/material';
import {TrendingUp,People,Payment,School,Warning,CheckCircle,Schedule,AttachMoney,} from '@mui/icons-material';
import api from '../../services/api';
import { useNavigate } from 'react-router-dom';

interface DashboardStats {
  totalStudents: number;
  totalPayments: number;
  pendingPayments: number;
  totalRevenue: number;
  pendingApprovals: number;
  overduePayments: number;
}

const AdminDashboard: React.FC = () => {
  const [stats, setStats] = useState<DashboardStats>({
    totalStudents: 0,
    totalPayments: 0,
    pendingPayments: 0,
    totalRevenue: 0,
    pendingApprovals: 0,
    overduePayments: 0,
  });
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    let isMounted = true;
    
    const loadData = async () => {
      if (isMounted) {
        await fetchDashboardData();
      }
    };
    
    loadData();
    
    return () => {
      isMounted = false;
    };
  }, []);

  const fetchDashboardData = async () => {
    try {
      // Parallel API calls for better performance
      const [studentsRes, paymentsRes, usersRes, notificationsRes, pendingStudentsRes] = await Promise.all([
        api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/Payment').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/User').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/Notification/unread-count').catch(() => ({ data: { success: false, data: 0 } })),
        api.get('/Student/pending-approvals').catch(() => ({ data: { success: false, data: [] } }))
      ]);

      // Use localStorage data for consistent calculations
      const recentPayments = JSON.parse(localStorage.getItem('recentPayments') || '[]');
      const paidItems = JSON.parse(localStorage.getItem('paidItems') || '[]');
 
      const totalRevenue = recentPayments.reduce((sum: number, p: any) => sum + p.amount, 0);
      const totalPayments = recentPayments.length;
    
    const totalFees = 49900; // Current total with fines
    const pendingAmount = Math.max(0, totalFees - totalRevenue);
    
    // Calculate overdue amounts with fines
    const currentDate = new Date();
    const overdueMonths = [
      { dueDate: '2025-06-15', amount: 2600 },
      { dueDate: '2025-07-15', amount: 2600 },
      { dueDate: '2025-08-15', amount: 2600 },
      { dueDate: '2025-09-15', amount: 2600 },
      { dueDate: '2025-10-15', amount: 2600 },
      { dueDate: '2025-11-15', amount: 2600 },
    ].filter(month => {
      const due = new Date(month.dueDate);
      const isPaid = paidItems.some((item: any) => {
        const itemDue = new Date(`${item.year}-${String(item.month).padStart(2, '0')}-15`);
        return itemDue.getTime() === due.getTime();
      });
      return currentDate > due && !isPaid;
    });
    
    const overdueAmount = overdueMonths.reduce((sum, month) => {
      const due = new Date(month.dueDate);
      const daysDiff = Math.floor((currentDate.getTime() - due.getTime()) / (1000 * 60 * 60 * 24));
      const fine = daysDiff * 50;
      return sum + month.amount + fine;
    }, 0);
    
      const pendingUsers = usersRes.data?.success ? usersRes.data.data.filter((u: any) => !u.isApproved).length : 0;
      const pendingStudents = pendingStudentsRes.data?.success ? pendingStudentsRes.data.data.length : 0;
      
      setStats({
        totalStudents: studentsRes.data?.success ? studentsRes.data.data.length : 1,
        totalPayments,
        pendingPayments: pendingAmount > 0 ? 1 : 0,
        totalRevenue,
        pendingApprovals: pendingUsers + pendingStudents,
        overduePayments: overdueAmount > 0 ? 1 : 0,
      });
    } catch (error) {
      console.error('Dashboard data fetch error:', error);
      // Fallback to localStorage calculations
      const recentPayments = JSON.parse(localStorage.getItem('recentPayments') || '[]');
      const totalRevenue = recentPayments.reduce((sum: number, p: any) => sum + p.amount, 0);
      setStats({
        totalStudents: 1,
        totalPayments: recentPayments.length,
        pendingPayments: 0,
        totalRevenue,
        pendingApprovals: 0,
        overduePayments: 0,
      });
    }
    
    setLoading(false);
  };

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
          border: `1px solid ${color}30`,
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
                String(value || 0)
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

  const recentActivities = [
    { text: 'New student registration pending approval', time: '2 minutes ago', type: 'warning' },
    { text: 'Payment received from John Doe', time: '15 minutes ago', type: 'success' },
    { text: 'Bus service request submitted', time: '1 hour ago', type: 'info' },
    { text: 'Support ticket resolved', time: '2 hours ago', type: 'success' },
  ];

  return (
    <Box className="animate-fade-in">
      {/* Header Section */}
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
        <Box sx={{ position: 'relative', zIndex: 1 }}>
          <Typography variant="h3" gutterBottom fontWeight="bold">
            Admin Dashboard
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Welcome to your comprehensive school management overview
          </Typography>
          <Typography variant="body1" sx={{ mt: 1, opacity: 0.8 }}>
            Monitor performance, manage operations, and drive success
          </Typography>
        </Box>
      </Box>

      {/* Stats Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.1s' }}>
            <StatCard
              title="Total Students"
              value={stats.totalStudents}
              icon={<School />}
              color="#1e3a8a"
              subtitle="Active enrollments"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.2s' }}>
            <StatCard
              title="Total Revenue"
              value={`₹${(stats.totalRevenue || 0).toLocaleString()}`}
              icon={<AttachMoney />}
              color="#10b981"
              subtitle="This academic year"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.3s' }}>
            <StatCard
              title="Pending Payments"
              value={stats.pendingPayments}
              icon={<Schedule />}
              color="#f59e0b"
              subtitle="Awaiting payment"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.4s' }}>
            <StatCard
              title="Overdue Payments"
              value={stats.overduePayments}
              icon={<Warning />}
              color="#ef4444"
              subtitle="Requires attention"
            />
          </Box>
        </Grid>
      </Grid>

      {/* Pending Approvals Section */}
      {stats.pendingApprovals > 0 && (
        <Grid container spacing={3} sx={{ mb: 4 }}>
          <Grid item xs={12} md={6}>
            <Card
              sx={{
                background: 'linear-gradient(135deg, #FF980015 0%, #FF980005 100%)',
                border: '1px solid #FF980030',
                cursor: 'pointer',
                transition: 'transform 0.2s, box-shadow 0.2s',
                '&:hover': {
                  transform: 'translateY(-2px)',
                  boxShadow: '0 8px 25px #FF980025',
                },
              }}
              onClick={() => navigate('/students?view=pending')}
            >
              <CardContent>
                <Box display="flex" alignItems="center" justifyContent="space-between">
                  <Box display="flex" alignItems="center" gap={2}>
                    <Avatar sx={{ bgcolor: '#FF9800', width: 48, height: 48 }}>
                      <School />
                    </Avatar>
                    <Box>
                      <Typography variant="h6" fontWeight="bold" color="#FF9800">
                        Student Approvals
                      </Typography>
                      <Typography variant="body2" color="textSecondary">
                        Student registrations awaiting approval
                      </Typography>
                    </Box>
                  </Box>
                  <Chip
                    label="Review Now"
                    color="warning"
                    variant="contained"
                    sx={{ fontWeight: 'bold' }}
                  />
                </Box>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={12} md={6}>
            <Card
              sx={{
                background: 'linear-gradient(135deg, #3B82F615 0%, #3B82F605 100%)',
                border: '1px solid #3B82F630',
                cursor: 'pointer',
                transition: 'transform 0.2s, box-shadow 0.2s',
                '&:hover': {
                  transform: 'translateY(-2px)',
                  boxShadow: '0 8px 25px #3B82F625',
                },
              }}
              onClick={() => navigate('/users')}
            >
              <CardContent>
                <Box display="flex" alignItems="center" justifyContent="space-between">
                  <Box display="flex" alignItems="center" gap={2}>
                    <Avatar sx={{ bgcolor: '#3B82F6', width: 48, height: 48 }}>
                      <People />
                    </Avatar>
                    <Box>
                      <Typography variant="h6" fontWeight="bold" color="#3B82F6">
                        User Approvals
                      </Typography>
                      <Typography variant="body2" color="textSecondary">
                        Staff/Parent registrations awaiting approval
                      </Typography>
                    </Box>
                  </Box>
                  <Chip
                    label="Review Now"
                    color="primary"
                    variant="contained"
                    sx={{ fontWeight: 'bold' }}
                  />
                </Box>
              </CardContent>
            </Card>
          </Grid>
        </Grid>
      )}

      <Grid container spacing={3}>
        <Grid item xs={12} md={8}>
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
                  <TrendingUp sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  Payment Overview
                </Typography>
              </Box>
              <Box sx={{ height: '300px', p: 2 }}>
                <Grid container spacing={2}>
                  <Grid item xs={12}>
                    <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                      <Typography variant="body1" fontWeight="bold">Total Revenue</Typography>
                      <Typography variant="h6" color="primary">₹{(stats.totalRevenue || 0).toLocaleString()}</Typography>
                    </Box>
                    <LinearProgress 
                      variant="determinate" 
                      value={stats.totalRevenue > 0 ? 100 : 0} 
                      sx={{ height: 8, borderRadius: 4, backgroundColor: '#e0e0e0' }}
                    />
                  </Grid>
                  <Grid item xs={12}>
                    <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                      <Typography variant="body1" fontWeight="bold">Pending Payments</Typography>
                      <Typography variant="h6" color="warning.main">{stats.pendingPayments || 0}</Typography>
                    </Box>
                    <LinearProgress 
                      variant="determinate" 
                      value={stats.pendingPayments > 0 ? 80 : 5} 
                      color="warning"
                      sx={{ height: 8, borderRadius: 4 }}
                    />
                  </Grid>
                  <Grid item xs={12}>
                    <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                      <Typography variant="body1" fontWeight="bold">Overdue Payments</Typography>
                      <Typography variant="h6" color="error.main">{stats.overduePayments || 0}</Typography>
                    </Box>
                    <LinearProgress 
                      variant="determinate" 
                      value={stats.overduePayments > 0 ? 60 : 2} 
                      color="error"
                      sx={{ height: 8, borderRadius: 4 }}
                    />
                  </Grid>
                  <Grid item xs={12}>
                    <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                      <Typography variant="body1" fontWeight="bold">Total Students</Typography>
                      <Typography variant="h6" color="info.main">{stats.totalStudents || 0}</Typography>
                    </Box>
                    <LinearProgress 
                      variant="determinate" 
                      value={Math.min((stats.totalStudents || 0) * 0.5, 100)} 
                      color="info"
                      sx={{ height: 8, borderRadius: 4 }}
                    />
                  </Grid>
                </Grid>
              </Box>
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
                    background: 'linear-gradient(135deg, #10b981 0%, #059669 100%)',
                    borderRadius: '50%',
                    p: 1.5,
                    mr: 2,
                  }}
                >
                  <Schedule sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  Recent Activities
                </Typography>
              </Box>
              <List sx={{ maxHeight: '300px', overflow: 'auto' }}>
                {recentActivities.map((activity, index) => (
                  <React.Fragment key={index}>
                    <ListItem alignItems="flex-start" sx={{ px: 0 }}>
                      <ListItemAvatar>
                        <Avatar
                          sx={{
                            bgcolor:
                              activity.type === 'success'
                                ? '#4CAF50'
                                : activity.type === 'warning'
                                ? '#FF9800'
                                : '#2196F3',
                            width: 32,
                            height: 32,
                          }}
                        >
                          {activity.type === 'success' ? (
                            <CheckCircle sx={{ fontSize: 16 }} />
                          ) : activity.type === 'warning' ? (
                            <Warning sx={{ fontSize: 16 }} />
                          ) : (
                            <TrendingUp sx={{ fontSize: 16 }} />
                          )}
                        </Avatar>
                      </ListItemAvatar>
                      <ListItemText
                        primary={activity.text}
                        secondary={activity.time}
                        primaryTypographyProps={{ fontSize: '0.9rem' }}
                        secondaryTypographyProps={{ fontSize: '0.8rem' }}
                      />
                    </ListItem>
                    {index < recentActivities.length - 1 && <Divider />}
                  </React.Fragment>
                ))}
              </List>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Grid container spacing={3} sx={{ mt: 2 }}>
        <Grid item xs={12} md={6}>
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
                    background: 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)',
                    borderRadius: '50%',
                    p: 1.5,
                    mr: 2,
                  }}
                >
                  <TrendingUp sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  Quick Actions
                </Typography>
              </Box>
              <Box display="flex" gap={1} flexWrap="wrap">
                <Chip
                  label="Approve Students"
                  color="primary"
                  variant="outlined"
                  clickable
                  onClick={() => navigate('/students')}
                  sx={{ mb: 1 }}
                />
                <Chip
                  label="Manage Payments"
                  color="secondary"
                  variant="outlined"
                  clickable
                  onClick={() => navigate('/payments')}
                  sx={{ mb: 1 }}
                />
                <Chip
                  label="Send Notifications"
                  color="warning"
                  variant="outlined"
                  clickable
                  onClick={() => navigate('/notifications')}
                  sx={{ mb: 1 }}
                />
                <Chip
                  label="Manage Classes"
                  color="info"
                  variant="outlined"
                  clickable
                  onClick={() => navigate('/class-sections')}
                  sx={{ mb: 1 }}
                />
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} md={6}>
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
                  <CheckCircle sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  System Status
                </Typography>
              </Box>
              <Box>
                <Box display="flex" justifyContent="space-between" alignItems="center" mb={1}>
                  <Typography variant="body2">Database</Typography>
                  <Chip label="Online" color="success" size="small" />
                </Box>
                <Box display="flex" justifyContent="space-between" alignItems="center" mb={1}>
                  <Typography variant="body2">Payment Gateway</Typography>
                  <Chip label="Active" color="success" size="small" />
                </Box>
                <Box display="flex" justifyContent="space-between" alignItems="center">
                  <Typography variant="body2">Email Service</Typography>
                  <Chip label="Running" color="success" size="small" />
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Box>
  );
};

export default AdminDashboard;