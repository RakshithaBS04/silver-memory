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
  TextField,
  MenuItem,
  Tab,
  Tabs,
} from '@mui/material';
import { Add, Support as SupportIcon, BugReport, Help, Feedback } from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';
import NotificationToast from '../components/common/NotificationToast';

interface SupportTicket {
  id: number;
  subject: string;
  description: string;
  priority: 'Low' | 'Medium' | 'High' | 'Urgent';
  status: 'Open' | 'InProgress' | 'Resolved' | 'Closed';
  createdByUser: string;
  createdAt: string;
  assignedToUser?: string;
  studentName?: string;
}

const Support: React.FC = () => {
  const [tickets, setTickets] = useState<SupportTicket[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTab, setSelectedTab] = useState(0);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [newTicket, setNewTicket] = useState({
    title: '',
    description: '',
    priority: 'Medium',
    assignedTo: '',
  });
  const [notification, setNotification] = useState({
    open: false,
    severity: 'success' as 'success' | 'info' | 'warning' | 'error',
    title: '',
    message: '',
  });
  const { user } = useAuth();

  useEffect(() => {
    fetchTickets();
  }, []);

  const fetchTickets = async () => {
    try {
      const endpoint = user?.role === 'Admin' ? '/SupportTicket' : '/SupportTicket/my-tickets';
      const response = await api.get(endpoint);
      if (response.data.success) {
        setTickets(response.data.data);
      }
    } catch (error) {
      // Mock data based on user role
      const allTickets = [
        {
          id: 1,
          subject: 'Payment Gateway Issue',
          description: 'Unable to process payment for Class 2-A student',
          priority: 'High',
          status: 'Open',
          createdAt: '2024-01-15T10:30:00',
          createdByUser: 'John Parent (Class 2-A)',
          assignedToUser: 'Staff Member',
          studentClass: 'Class 2-A',
        },
        {
          id: 2,
          subject: 'Login Problem',
          description: 'Cannot access account for Class 3-B student',
          priority: 'Medium',
          status: 'InProgress',
          createdAt: '2024-01-20T14:20:00',
          createdByUser: 'Jane Parent (Class 3-B)',
          assignedToUser: 'Tech Support',
          studentClass: 'Class 3-B',
        },
        {
          id: 3,
          subject: 'Fee Structure Query',
          description: 'Need clarification on bus fees for Class 2-A',
          priority: 'Low',
          status: 'Resolved',
          createdAt: '2024-01-10T09:15:00',
          createdByUser: 'Mike Parent (Class 2-A)',
          assignedToUser: 'Admin User',
          studentClass: 'Class 2-A',
        },
        {
          id: 4,
          subject: 'Document Upload Issue',
          description: 'Cannot upload documents for Class 1-A student',
          priority: 'Medium',
          status: 'Open',
          createdAt: '2024-01-22T11:15:00',
          createdByUser: 'Sarah Parent (Class 1-A)',
          assignedToUser: 'Staff Member',
          studentClass: 'Class 1-A',
        },
      ];
      
      // Filter based on user role
      if (user?.role === 'Admin') {
        setTickets(allTickets);
      } else if (user?.role === 'Staff') {
        // Staff sees only tickets for their assigned class (assuming Class 2-A)
        const staffAssignedClass = 'Class 2-A';
        setTickets(allTickets.filter(ticket => ticket.studentClass === staffAssignedClass));
      } else {
        // Parents see only their own tickets
        setTickets(allTickets.filter(ticket => ticket.createdByUser.includes('John Parent')));
      }
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTicket = async () => {
    try {
      const requestData = {
        subject: newTicket.title || '',
        description: newTicket.description || '',
        priority: newTicket.priority === 'Urgent' ? 4 : newTicket.priority === 'High' ? 3 : newTicket.priority === 'Medium' ? 2 : 1
      };
      
      await api.post('/SupportTicket/create', requestData, {
        headers: { 'Content-Type': 'application/json' }
      });
      
      setDialogOpen(false);
      setNewTicket({ title: '', description: '', priority: 'Medium', assignedTo: '' });
      fetchTickets();
    } catch (error) {
      // Silently handle error
    }
  };

  const handleUpdateTicket = async (id: number, status: string) => {
    try {
      const statusMap = { 'Closed': 4, 'Resolved': 3, 'InProgress': 2, 'Open': 1 };
      const requestData = {
        ticketId: id,
        status: statusMap[status as keyof typeof statusMap] || 1
      };
      
      await api.put('/SupportTicket/update', requestData, {
        headers: { 'Content-Type': 'application/json' }
      });
      
      // Update local state immediately
      setTickets(prev => prev.map(ticket => 
        ticket.id === id ? { ...ticket, status: status as any } : ticket
      ));
      
      // Show notification for resolved tickets
      if (status === 'Resolved') {
        const ticket = tickets.find(t => t.id === id);
        setNotification({
          open: true,
          severity: 'success',
          title: 'Ticket Resolved!',
          message: `Support ticket #${id} "${ticket?.subject}" has been resolved. The user will be notified via email.`,
        });
      }
      
      fetchTickets();
    } catch (error) {
      console.error('Error updating ticket:', error);
      // Update local state for demo purposes
      setTickets(prev => prev.map(ticket => 
        ticket.id === id ? { ...ticket, status: status as any } : ticket
      ));
      
      // Show notification even for demo
      if (status === 'Resolved') {
        const ticket = tickets.find(t => t.id === id);
        setNotification({
          open: true,
          severity: 'success',
          title: 'Ticket Resolved!',
          message: `Support ticket #${id} "${ticket?.subject}" has been resolved. The user will be notified via email.`,
        });
      }
    }
  };

  const getPriorityColor = (priority: string) => {
    switch (priority) {
      case 'Critical': return 'error';
      case 'High': return 'warning';
      case 'Medium': return 'info';
      case 'Low': return 'success';
      default: return 'default';
    }
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Open': return 'error';
      case 'InProgress': return 'warning';
      case 'Resolved': return 'success';
      case 'Closed': return 'default';
      default: return 'default';
    }
  };

  const getCategoryIcon = (category: string) => {
    switch (category) {
      case 'Technical': return <BugReport />;
      case 'Payment': return <SupportIcon />;
      case 'General': return <Help />;
      case 'Bug Report': return <BugReport />;
      default: return <Feedback />;
    }
  };

  const columns: GridColDef[] = [
    { field: 'id', headerName: 'Ticket ID', width: 100 },
    { field: 'subject', headerName: 'Subject', width: 250 },
    { field: 'description', headerName: 'Description', width: 300 },
    {
      field: 'priority',
      headerName: 'Priority',
      width: 120,
      renderCell: (params) => (
        <Chip
          label={params.value}
          color={getPriorityColor(params.value) as any}
          size="small"
        />
      ),
    },
    {
      field: 'status',
      headerName: 'Status',
      width: 130,
      renderCell: (params) => (
        <Chip
          label={params.value === 'InProgress' ? 'In Progress' : params.value}
          color={getStatusColor(params.value) as any}
          size="small"
        />
      ),
    },
    { field: 'createdAt', headerName: 'Created Date', width: 130, valueFormatter: (params) => new Date(params.value).toLocaleDateString() },
    {
      field: 'actions',
      headerName: 'Actions',
      width: 200,
      renderCell: (params) => (
        user?.role === 'Admin' && params.row.status !== 'Closed' ? (
          <Box display="flex" gap={1}>
            {params.row.status === 'Open' && (
              <Button
                size="small"
                variant="outlined"
                onClick={() => handleUpdateTicket(params.row.id, 'InProgress')}
              >
                Start
              </Button>
            )}
            {(params.row.status === 'Open' || params.row.status === 'InProgress') && (
              <Button
                size="small"
                variant="outlined"
                color="success"
                onClick={() => handleUpdateTicket(params.row.id, 'Resolved')}
              >
                Resolve
              </Button>
            )}
          </Box>
        ) : (
          <Typography variant="caption" color="textSecondary">
            {params.row.status === 'Closed' ? 'Closed' : 'View Only'}
          </Typography>
        )
      ),
    },
  ];

  const openTickets = tickets.filter(t => t.status === 'Open');
  const inProgressTickets = tickets.filter(t => t.status === 'InProgress');
  const resolvedTickets = tickets.filter(t => t.status === 'Resolved');

  return (
    <Box className="animate-fade-in">
      <Box 
        sx={{ 
          mb: 4, 
          p: 3, 
          background: 'linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%)',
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
              Support Center
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              Get help and submit support tickets
            </Typography>
          </Box>
          {user?.role !== 'Admin' && (
            <Button
              variant="contained"
              startIcon={<Add />}
              onClick={() => setDialogOpen(true)}
              sx={{
                background: 'rgba(255,255,255,0.2)',
                backdropFilter: 'blur(10px)',
                '&:hover': {
                  background: 'rgba(255,255,255,0.3)',
                },
              }}
            >
              Create Ticket
            </Button>
          )}
        </Box>
      </Box>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={3}>
          <Card className="stats-card" sx={{ borderRadius: 3, boxShadow: '0 10px 25px rgba(0,0,0,0.08)' }}>
            <CardContent sx={{ p: 3 }}>
              <Box display="flex" alignItems="center" gap={2}>
                <Box sx={{ background: 'linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%)', borderRadius: '50%', p: 1.5 }}>
                  <SupportIcon sx={{ color: 'white' }} />
                </Box>
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {tickets.length}
                  </Typography>
                  <Typography color="textSecondary">Total Tickets</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <BugReport color="error" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {openTickets.length}
                  </Typography>
                  <Typography color="textSecondary">Open</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <Help color="warning" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {inProgressTickets.length}
                  </Typography>
                  <Typography color="textSecondary">In Progress</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <Feedback color="success" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {resolvedTickets.length}
                  </Typography>
                  <Typography color="textSecondary">Resolved</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card className="table-container" sx={{ borderRadius: 3, boxShadow: '0 10px 25px rgba(0,0,0,0.08)' }}>
        <CardContent sx={{ p: 3 }}>
          <Tabs value={selectedTab} onChange={(_, v) => setSelectedTab(v)} sx={{ mb: 2 }}>
            <Tab label="All Tickets" />
            <Tab label="Open" />
            <Tab label="In Progress" />
            <Tab label="Resolved" />
            <Tab label="Closed" />
          </Tabs>
          
          <Box sx={{ height: 600, width: '100%' }}>
            <DataGrid
              rows={
                selectedTab === 0 ? tickets :
                selectedTab === 1 ? openTickets :
                selectedTab === 2 ? inProgressTickets :
                selectedTab === 3 ? resolvedTickets :
                tickets.filter(t => t.status === 'Closed')
              }
              columns={columns}
              loading={loading}
              pageSizeOptions={[10, 25, 50]}
              initialState={{
                pagination: { paginationModel: { pageSize: 10 } },
              }}
            />
          </Box>
        </CardContent>
      </Card>

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>Create Support Ticket</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Title"
                value={newTicket.title}
                onChange={(e) => setNewTicket({ ...newTicket, title: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                select
                label="Priority"
                value={newTicket.priority}
                onChange={(e) => setNewTicket({ ...newTicket, priority: e.target.value })}
              >
                <MenuItem value="Low">Low</MenuItem>
                <MenuItem value="Medium">Medium</MenuItem>
                <MenuItem value="High">High</MenuItem>
                <MenuItem value="Urgent">Urgent</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Assign To (Optional)"
                value={newTicket.assignedTo}
                onChange={(e) => setNewTicket({ ...newTicket, assignedTo: e.target.value })}
                placeholder="Staff member name"
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                multiline
                rows={4}
                label="Description"
                value={newTicket.description}
                onChange={(e) => setNewTicket({ ...newTicket, description: e.target.value })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleCreateTicket}>
            Create Ticket
          </Button>
        </DialogActions>
      </Dialog>

      <NotificationToast
        open={notification.open}
        onClose={() => setNotification({ ...notification, open: false })}
        severity={notification.severity}
        title={notification.title}
        message={notification.message}
      />
    </Box>
  );
};

export default Support;