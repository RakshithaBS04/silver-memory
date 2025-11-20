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
import { Add, DirectionsBus, CheckCircle, Schedule, Cancel } from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';

interface BusRequest {
  id: number;
  studentId: number;
  studentName: string;
  requestType: 'Add' | 'Remove' | 'Change';
  status: 'Pending' | 'Approved' | 'Rejected';
  newDistanceFromSchool?: number;
  reason?: string;
  adminNotes?: string;
  requestDate: string;
  processedDate?: string;
  processedByUser?: string;
}

const BusService: React.FC = () => {
  const [requests, setRequests] = useState<BusRequest[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTab, setSelectedTab] = useState(0);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [newRequest, setNewRequest] = useState({
    studentId: '',
    requestType: 'Add',
    newDistanceFromSchool: '',
    reason: '',
  });
  const { user } = useAuth();

  useEffect(() => {
    fetchRequests();
  }, []);

  const fetchRequests = async () => {
    try {
      setLoading(true);
      const endpoint = user?.role === 'Admin' ? '/BusService' : '/BusService/by-student/1';
      const response = await api.get(endpoint);
      if (response.data.success) {
        setRequests(response.data.data);
      }
    } catch (error) {
      console.error('Error fetching requests:', error);
    } finally {
      setLoading(false);
    }
  };

  const getNextId = () => {
    if (requests.length === 0) return 1;
    return Math.max(...requests.map(r => r.id)) + 1;
  };

  const handleCreateRequest = async () => {
    const newRequestData: BusRequest = {
      id: getNextId(),
      studentId: parseInt(newRequest.studentId) || 1,
      studentName: 'Hari BS (Class 2-A)',
      requestType: newRequest.requestType as 'Add' | 'Remove' | 'Change',
      status: 'Pending',
      newDistanceFromSchool: parseFloat(newRequest.newDistanceFromSchool) || undefined,
      reason: newRequest.reason,
      requestDate: new Date().toISOString().split('T')[0],
    };
    
    setRequests(prev => [newRequestData, ...prev]);
    setDialogOpen(false);
    setNewRequest({ studentId: '', requestType: 'Add', newDistanceFromSchool: '', reason: '' });
  };

  const handleProcessRequest = async (id: number, status: 'Approved' | 'Rejected') => {
    setRequests(prev => prev.map(request => 
      request.id === id 
        ? { 
            ...request, 
            status, 
            processedDate: new Date().toISOString().split('T')[0],
            processedByUser: user?.firstName || 'Admin'
          }
        : request
    ));
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Approved': return 'success';
      case 'Pending': return 'warning';
      case 'Rejected': return 'error';
      default: return 'default';
    }
  };

  const columns: GridColDef[] = [
    { field: 'id', headerName: 'Request ID', width: 100 },
    { field: 'studentName', headerName: 'Student Name', width: 180 },
    { 
      field: 'requestType', 
      headerName: 'Service Type', 
      width: 130,
      renderCell: (params) => (
        <Chip
          label={params.value}
          color={params.value === 'Add' ? 'success' : params.value === 'Remove' ? 'error' : 'info'}
          size="small"
          variant="outlined"
        />
      ),
    },
    { 
      field: 'newDistanceFromSchool', 
      headerName: 'Distance (km)', 
      width: 130,
      renderCell: (params) => params.value ? `${params.value} km` : 'N/A'
    },
    { field: 'reason', headerName: 'Reason/Notes', width: 250 },
    {
      field: 'status',
      headerName: 'Status',
      width: 130,
      renderCell: (params) => (
        <Chip
          label={params.value}
          color={getStatusColor(params.value) as any}
          size="small"
          icon={
            params.value === 'Approved' ? <CheckCircle /> :
            params.value === 'Pending' ? <Schedule /> : <Cancel />
          }
        />
      ),
    },
    { 
      field: 'requestDate', 
      headerName: 'Request Date', 
      width: 130,
      valueFormatter: (params) => new Date(params.value).toLocaleDateString()
    },
    {
      field: 'actions',
      headerName: 'Actions',
      width: 180,
      renderCell: (params) => {
        return user?.role === 'Admin' && params.row.status === 'Pending' ? (
          <Box display="flex" gap={1}>
            <Button
              size="small"
              variant="contained"
              color="success"
              onClick={() => handleProcessRequest(params.row.id, 'Approved')}
            >
              Approve
            </Button>
            <Button
              size="small"
              variant="contained"
              color="error"
              onClick={() => handleProcessRequest(params.row.id, 'Rejected')}
            >
              Reject
            </Button>
          </Box>
        ) : (
          <Typography variant="body2" color="textSecondary">
            {params.row.status === 'Pending' ? 'Awaiting Review' : params.row.status}
          </Typography>
        );
      },
    },
  ];

  const pendingRequests = requests.filter(r => r.status === 'Pending');
  const approvedRequests = requests.filter(r => r.status === 'Approved');

  return (
    <Box className="animate-fade-in">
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
        <Box sx={{ position: 'relative', zIndex: 1, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Box>
            <Typography variant="h3" gutterBottom fontWeight="bold">
              Bus Service Management
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              Manage bus service requests and routes
            </Typography>
          </Box>
          {user?.role === 'Parent' && (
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
              Request Bus Service
            </Button>
          )}
        </Box>
      </Box>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} md={8}>
          <Grid container spacing={3}>
            <Grid item xs={12} sm={4}>
              <Card className="stats-card" sx={{ borderRadius: 3, boxShadow: '0 10px 25px rgba(0,0,0,0.08)' }}>
                <CardContent sx={{ p: 3 }}>
                  <Box display="flex" alignItems="center" gap={2}>
                    <Box sx={{ background: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%)', borderRadius: '50%', p: 1.5 }}>
                      <DirectionsBus sx={{ color: 'white' }} />
                    </Box>
                    <Box>
                      <Typography variant="h4" fontWeight="bold">
                        {requests.length}
                      </Typography>
                      <Typography color="textSecondary">Total Requests</Typography>
                    </Box>
                  </Box>
                </CardContent>
              </Card>
            </Grid>
            <Grid item xs={12} sm={4}>
              <Card>
                <CardContent>
                  <Box display="flex" alignItems="center" gap={2}>
                    <Schedule color="warning" />
                    <Box>
                      <Typography variant="h4" fontWeight="bold">
                        {pendingRequests.length}
                      </Typography>
                      <Typography color="textSecondary">Pending</Typography>
                    </Box>
                  </Box>
                </CardContent>
              </Card>
            </Grid>
            <Grid item xs={12} sm={4}>
              <Card>
                <CardContent>
                  <Box display="flex" alignItems="center" gap={2}>
                    <CheckCircle color="success" />
                    <Box>
                      <Typography variant="h4" fontWeight="bold">
                        {approvedRequests.length}
                      </Typography>
                      <Typography color="textSecondary">Approved</Typography>
                    </Box>
                  </Box>
                </CardContent>
              </Card>
            </Grid>
          </Grid>
        </Grid>
        <Grid item xs={12} md={4}>
          <Card>
            <CardContent>
              <Typography variant="h6" fontWeight="bold" color="primary.main" mb={2}>
                Bus Fee Structure
              </Typography>
              <Box display="flex" flexDirection="column" gap={1}>
                <Box display="flex" justifyContent="space-between">
                  <Typography variant="body2">Under 5 km:</Typography>
                  <Typography variant="body2" fontWeight="bold">₹8,000</Typography>
                </Box>
                <Box display="flex" justifyContent="space-between">
                  <Typography variant="body2">5-10 km:</Typography>
                  <Typography variant="body2" fontWeight="bold">₹15,000</Typography>
                </Box>
                <Box display="flex" justifyContent="space-between">
                  <Typography variant="body2">10-20 km:</Typography>
                  <Typography variant="body2" fontWeight="bold">₹20,000</Typography>
                </Box>
                <Box display="flex" justifyContent="space-between">
                  <Typography variant="body2">Above 20 km:</Typography>
                  <Typography variant="body2" fontWeight="bold">₹30,000</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card className="table-container" sx={{ borderRadius: 3, boxShadow: '0 10px 25px rgba(0,0,0,0.08)' }}>
        <CardContent sx={{ p: 3 }}>
          <Tabs value={selectedTab} onChange={(_, v) => setSelectedTab(v)} sx={{ mb: 2 }}>
            <Tab label="All Requests" />
            <Tab label="Pending" />
            <Tab label="Approved" />
          </Tabs>
          
          <Box sx={{ height: 600, width: '100%' }}>
            <DataGrid
              rows={
                selectedTab === 0 ? requests :
                selectedTab === 1 ? pendingRequests : approvedRequests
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

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Request Bus Service</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Student ID"
                value={newRequest.studentId}
                onChange={(e) => setNewRequest({ ...newRequest, studentId: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                select
                label="Request Type"
                value={newRequest.requestType}
                onChange={(e) => setNewRequest({ ...newRequest, requestType: e.target.value })}
              >
                <MenuItem value="Add">Add Bus Service</MenuItem>
                <MenuItem value="Remove">Remove Bus Service</MenuItem>
                <MenuItem value="Change">Change Bus Service</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                type="number"
                label="Distance from School (km)"
                value={newRequest.newDistanceFromSchool}
                onChange={(e) => setNewRequest({ ...newRequest, newDistanceFromSchool: e.target.value })}
                disabled={newRequest.requestType === 'Remove'}
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                multiline
                rows={3}
                label="Reason"
                value={newRequest.reason}
                onChange={(e) => setNewRequest({ ...newRequest, reason: e.target.value })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleCreateRequest}>
            Submit Request
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default BusService;