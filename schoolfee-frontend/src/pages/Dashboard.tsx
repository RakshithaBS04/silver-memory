import React from 'react';
import { useAuth } from '../context/AuthContext';
import AdminDashboard from '../components/dashboard/AdminDashboard';
import ParentDashboard from '../components/dashboard/ParentDashboard';
import StaffDashboard from '../components/dashboard/StaffDashboard';
import { Box, Typography } from '@mui/material';

const Dashboard: React.FC = () => {
  const { user } = useAuth();

  const renderDashboard = () => {
    switch (user?.role) {
      case 'Admin':
        return <AdminDashboard />;
      case 'Staff':
        return <StaffDashboard />;
      case 'Parent':
        return <ParentDashboard />;
      default:
        return (
          <Box>
            <Typography variant="h4" gutterBottom>
              Dashboard
            </Typography>
            <Typography>Welcome to SchoolFee Pro</Typography>
          </Box>
        );
    }
  };

  return renderDashboard();
};

export default Dashboard;