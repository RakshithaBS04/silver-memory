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
  Alert,
  Snackbar,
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
  studentId_Display: string;
  requestType: number | null;
  status: number | null;
  newDistanceFromSchool?: number;
  reason?: string;
  adminNotes?: string;
  requestDate: string;
  processedDate?: string;
  processedByUser?: string;
}

interface Student {
  id: number;
  firstName: string;
  lastName: string;
  studentId: string;
}

const BusService: React.FC = () => {
  const [requests, setRequests] = useState<BusRequest[]>([]);
  const [students, setStudents] = useState<Student[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTab, setSelectedTab] = useState(0);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [processDialogOpen, setProcessDialogOpen] = useState(false);
  const [selectedRequest, setSelectedRequest] = useState<BusRequest | null>(null);
  const [adminNotes, setAdminNotes] = useState('');
  const [newRequest, setNewRequest] = useState({
    studentId: '',
    requestType: 1,
    newDistanceFromSchool: '',
    reason: '',
  });
  const [snackbar, setSnackbar] = useState({ open: false, message: '', severity: 'success' as 'success' | 'error' });
  const { user } = useAuth();

  useEffect(() => {
    fetchRequests();
    if (user?.role === 'Parent') {
      fetchStudents();
    }
  }, [user]);

  const fetchRequests = async () => {
    try {
      setLoading(true);
      const response = await api.get('/BusService');
      if (response.data.success) {
        setRequests(response.data.data);
      }
    } catch (error) {
      console.error('Error fetching requests:', error);
      setSnackbar({ open: true, message: 'Failed to fetch requests', severity: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const fetchStudents = async () => {
    try {
      const response = await api.get('/Student');
      if (response.data.success) {
        const userStudents = response.data.data.filter((student: any) => 
          student.parentUserId === user?.id
        );
        setStudents(userStudents);
      }
    } catch (error) {
      console.error('Error fetching students:', error);
    }
  };

  const handleCreateRequest = async () => {
    try {
      const formData = new FormData();
      formData.append('StudentId', newRequest.studentId);
      formData.append('RequestType', newRequest.requestType.toString());
      if (newRequest.newDistanceFromSchool) {
        formData.append('NewDistanceFromSchool', newRequest.newDistanceFromSchool);
      }
      if (newRequest.reason) {
        formData.append('Reason', newRequest.reason);
      }

      const response = await api.post('/BusService/request', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      if (response.data.success) {
        setSnackbar({ open: true, message: 'Request submitted successfully', severity: 'success' });
        fetchRequests();
        setDialogOpen(false);
        setNewRequest({ studentId: '', requestType: 1, newDistanceFromSchool: '', reason: '' });
      }
    } catch (error: any) {
      setSnackbar({ 
        open: true, 
        message: error.response?.data?.message || 'Failed to submit request', 
        severity: 'error' 
      });
    }
  };

  const handleProcessRequest = async (status: number, request?: BusRequest) => {
    const requestToProcess = request || selectedRequest;
    if (!requestToProcess) return;
    
    try {
      const formData = new FormData();
      formData.append('RequestId', requestToProcess.id.toString());
      formData.append('Status', status.toString());
      if (adminNotes) {
        formData.append('AdminNotes', adminNotes);
      }

      const response = await api.post('/BusService/process', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      if (response.data.success) {
        setSnackbar({ open: true, message: 'Request processed successfully', severity: 'success' });
        fetchRequests();
        setProcessDialogOpen(false);
        setSelectedRequest(null);
        setAdminNotes('');
      }
    } catch (error: any) {
      setSnackbar({ 
        open: true, 
        message: error.response?.data?.message || 'Failed to process request', 
        severity: 'error' 
      });
    }
  };

  const getStatusColor = (status: any) => {
    if (status === null || status === undefined) return 'warning';
    if (status === 'Approved') return 'success';
    if (status === 'Pending') return 'warning';
    if (status === 'Rejected') return 'error';
    switch (status) {
      case 2: return 'success'; // Approved
      case 1: return 'warning'; // Pending
      case 3: return 'error';   // Rejected
      default: return 'warning';
    }
  };

  const getStatusText = (status: any) => {
    if (status === null || status === undefined) return 'Pending';
    if (typeof status === 'string') return status;
    switch (status) {
      case 1: return 'Pending';
      case 2: return 'Approved';
      case 3: return 'Rejected';
      default: return 'Pending';
    }
  };

  const getRequestTypeText = (type: number | null | undefined) => {
    if (type === null || type === undefined) return 'Add';
    switch (type) {
      case 1: return 'Add';
      case 2: return 'Remove';
      case 3: return 'Change';
      default: return 'Add';
    }
  };

  const getRequestTypeColor = (type: number | null | undefined) => {
    if (type === null || type === undefined) return 'success';
    switch (type) {
      case 1: return 'success'; // Add
      case 2: return 'error';   // Remove
      case 3: return 'info';    // Change
      default: return 'success';
    }
  };

  const columns: GridColDef[] = [
    { field: 'id', headerName: 'Request ID', width: 100 },
    { field: 'studentName', headerName: 'Student Name', width: 180 },
    { field: 'studentId_Display', headerName: 'Student ID', width: 120 },
    { 
      field: 'requestType', 
      headerName: 'Service Type', 
      width: 130,
      renderCell: (params) => (
        <Chip
          label={getRequestTypeText(params.value)}
          color={getRequestTypeColor(params.value) as any}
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
    { field: 'reason', headerName: 'Reason/Notes', width: 200 },
    {
      field: 'status',
      headerName: 'Status',
      width: 130,
      renderCell: (params) => (
        <Chip
          label={getStatusText(params.value)}
          color={getStatusColor(params.value) as any}
          size="small"
          icon={
            params.value === 2 ? <CheckCircle /> :
            params.value === 1 ? <Schedule /> : <Cancel />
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
      sortable: false,
      filterable: false,
      renderCell: (params) => {
        const isPending = params.row.status === 'Pending' || params.row.status === 1 || params.row.status === null || params.row.status === undefined;
        const isAdmin = user?.role === 'Admin';
        
        if (isAdmin && isPending) {
          return (
            <Box display="flex" gap={1}>
              <Button
                size="small"
                variant="contained"
                color="success"
                onClick={() => handleProcessRequest(2, params.row)}
              >
                Approve
              </Button>
              <Button
                size="small"
                variant="contained"
                color="error"
                onClick={() => handleProcessRequest(3, params.row)}
              >
                Reject
              </Button>
            </Box>
          );
        }
        
        return (
          <Button
            size="small"
            variant="outlined"
            onClick={() => {
              setSelectedRequest(params.row);
              setProcessDialogOpen(true);
            }}
          >
            View
          </Button>
        );
      },
    },
  ];

  const pendingRequests = requests.filter(r => r.status === 'Pending' || r.status === 1 || r.status === null || r.status === undefined);
  const approvedRequests = requests.filter(r => r.status === 'Approved' || r.status === 2);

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
                select
                label="Select Student"
                value={newRequest.studentId}
                onChange={(e) => setNewRequest({ ...newRequest, studentId: e.target.value })}
                disabled={students.length === 0}
                helperText={students.length === 0 ? 'No students found' : ''}
              >
                {students.map((student) => (
                  <MenuItem key={student.id} value={student.id.toString()}>
                    {student.firstName} {student.lastName} ({student.studentId})
                  </MenuItem>
                ))}
              </TextField>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                select
                label="Request Type"
                value={newRequest.requestType}
                onChange={(e) => setNewRequest({ ...newRequest, requestType: parseInt(e.target.value) })}
              >
                <MenuItem value={1}>Add Bus Service</MenuItem>
                <MenuItem value={2}>Remove Bus Service</MenuItem>
                <MenuItem value={3}>Change Bus Service</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                type="number"
                label="Distance from School (km)"
                value={newRequest.newDistanceFromSchool}
                onChange={(e) => setNewRequest({ ...newRequest, newDistanceFromSchool: e.target.value })}
                disabled={newRequest.requestType === 2}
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
          <Button 
            variant="contained" 
            onClick={handleCreateRequest}
            disabled={!newRequest.studentId || (newRequest.requestType !== 2 && !newRequest.newDistanceFromSchool)}
          >
            Submit Request
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog open={processDialogOpen} onClose={() => setProcessDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{user?.role === 'Admin' && (selectedRequest?.status === 1 || selectedRequest?.status === null || selectedRequest?.status === undefined) ? 'Process Bus Service Request' : 'Bus Service Request Details'}</DialogTitle>
        <DialogContent>
          {selectedRequest && (
            <Box sx={{ mt: 2 }}>
              <Typography variant="body1" gutterBottom>
                <strong>Student:</strong> {selectedRequest.studentName}
              </Typography>
              <Typography variant="body1" gutterBottom>
                <strong>Request Type:</strong> {getRequestTypeText(selectedRequest.requestType)}
              </Typography>
              {selectedRequest.newDistanceFromSchool && (
                <Typography variant="body1" gutterBottom>
                  <strong>Distance:</strong> {selectedRequest.newDistanceFromSchool} km
                </Typography>
              )}
              {selectedRequest.reason && (
                <Typography variant="body1" gutterBottom>
                  <strong>Reason:</strong> {selectedRequest.reason}
                </Typography>
              )}
              <Typography variant="body1" gutterBottom>
                <strong>Status:</strong> {getStatusText(selectedRequest.status)}
              </Typography>
              {selectedRequest.adminNotes && (
                <Typography variant="body1" gutterBottom>
                  <strong>Admin Notes:</strong> {selectedRequest.adminNotes}
                </Typography>
              )}
              {user?.role === 'Admin' && (selectedRequest.status === 1 || selectedRequest.status === null || selectedRequest.status === undefined) && (
                <TextField
                  fullWidth
                  multiline
                  rows={3}
                  label="Admin Notes"
                  value={adminNotes}
                  onChange={(e) => setAdminNotes(e.target.value)}
                  sx={{ mt: 2 }}
                />
              )}
            </Box>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setProcessDialogOpen(false)}>Close</Button>
          {user?.role === 'Admin' && (selectedRequest?.status === 1 || selectedRequest?.status === null || selectedRequest?.status === undefined) && (
            <>
              <Button 
                variant="contained" 
                color="error"
                onClick={() => handleProcessRequest(3)}
              >
                Reject
              </Button>
              <Button 
                variant="contained" 
                color="success"
                onClick={() => handleProcessRequest(2)}
              >
                Approve
              </Button>
            </>
          )}
        </DialogActions>
      </Dialog>

      <Snackbar
        open={snackbar.open}
        autoHideDuration={6000}
        onClose={() => setSnackbar({ ...snackbar, open: false })}
      >
        <Alert severity={snackbar.severity} onClose={() => setSnackbar({ ...snackbar, open: false })}>
          {snackbar.message}
        </Alert>
      </Snackbar>
    </Box>
  );
};

export default BusService;