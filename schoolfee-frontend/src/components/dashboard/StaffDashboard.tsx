import React, { useState, useEffect } from 'react';
import {
  Grid,
  Card,
  CardContent,
  Typography,
  Box,
  Avatar,
  LinearProgress,
  Chip,
  List,
  ListItem,
  ListItemText,
  ListItemAvatar,
  Button,
} from '@mui/material';
import {
  School,
  People,
  Assignment,
  CheckCircle,
  Schedule,
  Warning,
} from '@mui/icons-material';
import api from '../../services/api';
import { useNavigate } from 'react-router-dom';

interface StaffDashboardData {
  classSection: string;
  totalStudents: number;
  studentsWithPendingFees: number;
  assignedTickets: number;
  recentTickets: Array<{
    id: number;
    subject: string;
    status: string;
    createdAt: string;
  }>;
}

const StaffDashboard: React.FC = () => {
  const [data, setData] = useState<StaffDashboardData>({
    classSection: 'Not Assigned',
    totalStudents: 0,
    studentsWithPendingFees: 0,
    assignedTickets: 0,
    recentTickets: [],
  });
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    fetchDashboardData();
  }, []);

  const fetchDashboardData = async () => {
    try {
      // Use consolidated endpoint
      const response = await api.get('/Dashboard/consolidated');
      const consolidatedData = response.data?.data;
      
      if (consolidatedData?.staffData) {
        const staffData = consolidatedData.staffData;
        setData({
          classSection: staffData.classSection || 'Not Assigned',
          totalStudents: staffData.totalStudents || 0,
          studentsWithPendingFees: staffData.studentsWithPendingFees || 0,
          assignedTickets: staffData.assignedTickets || 0,
          recentTickets: staffData.recentTickets || [],
        });
      } else {
        // Fallback to individual endpoint
        const staffResponse = await api.get('/Dashboard/staff');
        if (staffResponse.data.success) {
          setData(staffResponse.data.data);
        } else {
          throw new Error('Staff dashboard data not available');
        }
      }
    } catch (error) {
      console.error('Staff dashboard fetch error:', error);
      // No fallback - only show database data
      setData({
        classSection: 'Not Assigned',
        totalStudents: 0,
        studentsWithPendingFees: 0,
        assignedTickets: 0,
        recentTickets: [],
      });
    } finally {
      setLoading(false);
    }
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

  const getActivityIcon = (type: string) => {
    switch (type) {
      case 'payment': return <CheckCircle sx={{ color: '#4CAF50' }} />;
      case 'student': return <People sx={{ color: '#2196F3' }} />;
      case 'support': return <Assignment sx={{ color: '#FF9800' }} />;
      default: return <Schedule sx={{ color: '#9E9E9E' }} />;
    }
  };

  return (
    <Box className="animate-fade-in">
      {/* Header Section */}
      <Box 
        sx={{ 
          mb: 4, 
          p: 3, 
          background: 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)',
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
            Staff Dashboard
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Manage your classes and support students
          </Typography>
          <Typography variant="body1" sx={{ mt: 1, opacity: 0.8 }}>
            Track student progress, handle support tickets, and collaborate
          </Typography>
        </Box>
      </Box>

      {/* Stats Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.1s' }}>
            <StatCard
              title="Assigned Class"
              value={data.classSection}
              icon={<School />}
              color="#1e3a8a"
              subtitle="Your assigned class section"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.2s' }}>
            <StatCard
              title="Total Students"
              value={data.totalStudents}
              icon={<People />}
              color="#10b981"
              subtitle="Students in your class"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.3s' }}>
            <StatCard
              title="Pending Fees"
              value={data.studentsWithPendingFees}
              icon={<Warning />}
              color="#f59e0b"
              subtitle="Students with pending fees"
            />
          </Box>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Box className="animate-slide-up" sx={{ animationDelay: '0.4s' }}>
            <StatCard
              title="Support Tickets"
              value={data.assignedTickets}
              icon={<Assignment />}
              color="#8b5cf6"
              subtitle="Tickets assigned to you"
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
                    background: 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)',
                    borderRadius: '50%',
                    p: 1.5,
                    mr: 2,
                  }}
                >
                  <School sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  Class Information
                </Typography>
              </Box>
              <Card variant="outlined">
                <CardContent>
                  <Box display="flex" justifyContent="space-between" alignItems="center">
                    <Box>
                      <Typography variant="h6" fontWeight="bold">
                        {data.classSection}
                      </Typography>
                      <Typography variant="body2" color="textSecondary">
                        {data.totalStudents} students
                      </Typography>
                      <Typography variant="body2" color="warning.main">
                        {data.studentsWithPendingFees} students with pending fees
                      </Typography>
                    </Box>
                    <Avatar sx={{ bgcolor: 'primary.main' }}>
                      <School />
                    </Avatar>
                  </Box>
                  <Box mt={2} display="flex" gap={1}>
                    <Button 
                      size="small" 
                      variant="outlined"
                      onClick={() => navigate('/students')}
                      disabled={data.classSection === 'Not Assigned'}
                    >
                      View Students
                    </Button>
                    <Button 
                      size="small" 
                      variant="outlined"
                      onClick={() => navigate('/payments')}
                      disabled={data.classSection === 'Not Assigned'}
                    >
                      View Payments
                    </Button>
                  </Box>
                </CardContent>
              </Card>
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
                    background: 'linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%)',
                    borderRadius: '50%',
                    p: 1.5,
                    mr: 2,
                  }}
                >
                  <Assignment sx={{ color: 'white', fontSize: '1.5rem' }} />
                </Box>
                <Typography variant="h5" fontWeight="bold" color="text.primary">
                  Recent Activities
                </Typography>
              </Box>
              <List sx={{ maxHeight: '300px', overflow: 'auto' }}>
                {data.recentTickets && data.recentTickets.length > 0 ? (
                  data.recentTickets.map((ticket) => (
                    <ListItem key={ticket.id} sx={{ px: 0 }}>
                      <ListItemAvatar>
                        <Avatar sx={{ bgcolor: 'transparent' }}>
                          <Assignment />
                        </Avatar>
                      </ListItemAvatar>
                      <ListItemText
                        primary={ticket.subject}
                        secondary={`${ticket.status} • ${new Date(ticket.createdAt).toLocaleDateString()}`}
                      />
                    </ListItem>
                  ))
                ) : (
                  <ListItem>
                    <ListItemText
                      primary="No recent tickets"
                      secondary="All caught up!"
                    />
                  </ListItem>
                )}
              </List>
              <Button variant="outlined" fullWidth sx={{ mt: 2 }}>
                View All Activities
              </Button>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Grid container spacing={3} sx={{ mt: 2 }}>
        <Grid item xs={12}>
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
                  Quick Actions
                </Typography>
              </Box>
              <Box display="flex" gap={1} flexWrap="wrap">
                <Chip 
                  label="View Payments" 
                  color="primary" 
                  variant="outlined" 
                  clickable 
                  onClick={() => navigate('/payments')}
                />
                <Chip 
                  label="Update Records" 
                  color="secondary" 
                  variant="outlined" 
                  clickable 
                  onClick={() => navigate('/students')}
                />
                <Chip 
                  label="Contact Parents" 
                  color="success" 
                  variant="outlined" 
                  clickable 
                  onClick={() => navigate('/notifications')}
                />
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Box>
  );
};

export default StaffDashboard;