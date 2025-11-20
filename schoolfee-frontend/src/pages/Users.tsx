import React, { useState, useEffect } from 'react';
// Force reload
import {
  Box,
  Card,
  CardContent,
  Typography,
  Button,
  Grid,
  Chip,
  Avatar,
  Tab,
  Tabs,
  TextField,
  InputAdornment,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  MenuItem,
} from '@mui/material';
import {
  People,
  Search,
  PersonAdd,
  AdminPanelSettings,
  School,
  FamilyRestroom,
  CheckCircle,
  Schedule,
} from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import api from '../services/api';

interface UserData {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: 'Admin' | 'Staff' | 'Parent';
  isApproved: boolean;
  phoneNumber: string;
  createdAt: string;
  classSectionId?: number;
}

interface StudentData {
  id: number;
  studentId: string;
  firstName: string;
  lastName: string;
  parentEmail: string;
  parentContact: string;
  class: number;
  section: string;
  status: string;
  createdAt: string;
}

const Users: React.FC = () => {
  const [users, setUsers] = useState<UserData[]>([]);
  const [pendingUsers, setPendingUsers] = useState<UserData[]>([]);
  const [pendingStudents, setPendingStudents] = useState<StudentData[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTab, setSelectedTab] = useState(0);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedUser, setSelectedUser] = useState<UserData | null>(null);
  const [selectedStudent, setSelectedStudent] = useState<StudentData | null>(null);
  const [approvalDialogOpen, setApprovalDialogOpen] = useState(false);
  const [studentApprovalDialogOpen, setStudentApprovalDialogOpen] = useState(false);
  const [classAssignDialogOpen, setClassAssignDialogOpen] = useState(false);
  const [classSections, setClassSections] = useState<any[]>([]);
  const [selectedClassSection, setSelectedClassSection] = useState('');
  const [linkParentDialogOpen, setLinkParentDialogOpen] = useState(false);
  const [selectedParent, setSelectedParent] = useState<UserData | null>(null);
  const [studentIdToLink, setStudentIdToLink] = useState('');

  useEffect(() => {
    fetchAllData();
  }, []);

  const fetchAllData = async () => {
    try {
      // Parallel API calls for better performance
      const [usersRes, pendingUsersRes, pendingStudentsRes, classesRes] = await Promise.all([
        api.get('/User').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/User/pending-approvals').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/Student/pending-approvals').catch(() => ({ data: { success: false, data: [] } })),
        api.get('/ClassSection').catch(() => ({ data: { success: false, data: [] } }))
      ]);

      if (usersRes.data?.success) {
        setUsers(usersRes.data.data);
      } else {
        // Fallback mock data
        setUsers([
          {
            id: 1,
            firstName: 'John',
            lastName: 'Admin',
            email: 'admin@school.com',
            role: 'Admin',
            isApproved: true,
            phoneNumber: '+1234567890',
            createdAt: '2024-01-01T10:00:00',
          }
        ]);
      }

      if (pendingUsersRes.data?.success) {
        setPendingUsers(pendingUsersRes.data.data);
      } else {
        setPendingUsers([]);
      }

      if (pendingStudentsRes.data?.success) {
        setPendingStudents(pendingStudentsRes.data.data);
      } else {
        setPendingStudents([]);
      }

      if (classesRes.data?.success) {
        setClassSections(classesRes.data.data);
      } else {
        setClassSections([]);
      }
    } catch (error) {
      console.error('Users data fetch error:', error);
      setUsers([]);
      setPendingUsers([]);
      setPendingStudents([]);
      setClassSections([]);
    } finally {
      setLoading(false);
    }
  };

  const fetchUsers = async () => {
    try {
      const response = await api.get('/User');
      if (response.data.success) {
        setUsers(response.data.data);
      }
    } catch (error) {
      // Mock data
      setUsers([
        {
          id: 1,
          firstName: 'John',
          lastName: 'Admin',
          email: 'admin@school.com',
          role: 'Admin',
          isApproved: true,
          phoneNumber: '+1234567890',
          createdAt: '2024-01-01T10:00:00',
        },
        {
          id: 2,
          firstName: 'Jane',
          lastName: 'Staff',
          email: 'staff@school.com',
          role: 'Staff',
          isApproved: true,
          phoneNumber: '+1234567891',
          createdAt: '2024-01-05T14:30:00',
          classSectionId: 1,
        },
      ]);
    }
  };

  const fetchPendingUsers = async () => {
    try {
      const response = await api.get('/User/pending-approvals');
      if (response.data.success) {
        setPendingUsers(response.data.data);
      }
    } catch (error) {
      // Mock data
      setPendingUsers([
        {
          id: 3,
          firstName: 'Mike',
          lastName: 'Parent',
          email: 'parent@school.com',
          role: 'Parent',
          isApproved: false,
          phoneNumber: '+1234567892',
          createdAt: '2024-01-20T09:15:00',
        },
      ]);
    }
  };

  const fetchPendingStudents = async () => {
    try {
      const response = await api.get('/Student/pending-approvals');
      if (response.data.success) {
        setPendingStudents(response.data.data);
      }
    } catch (error) {
      console.error('Error fetching pending students:', error);
      setPendingStudents([]);
    } finally {
      setLoading(false);
    }
  };

  const fetchClassSections = async () => {
    try {
      const response = await api.get('/ClassSection');
      if (response.data.success) {
        setClassSections(response.data.data);
      }
    } catch (error) {
      // Mock data
      setClassSections([
        { id: 1, class: 1, section: 'A' },
        { id: 2, class: 1, section: 'B' },
        { id: 3, class: 2, section: 'A' },
      ]);
    }
  };

  const handleApproveUser = async (userId: number) => {
    try {
      const formData = new FormData();
      formData.append('userId', userId.toString());
      formData.append('isApproved', 'true');
      
      await api.post('/User/approve', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      fetchUsers();
      fetchPendingUsers();
      setApprovalDialogOpen(false);
    } catch (error) {
      console.error('Error approving user:', error);
    }
  };

  const handleApproveStudent = async (studentId: number) => {
    try {
      const formData = new FormData();
      formData.append('studentId', studentId.toString());
      formData.append('status', '2'); // Approved status
      
      await api.post('/Student/approve', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      fetchPendingStudents();
      setStudentApprovalDialogOpen(false);
    } catch (error) {
      console.error('Error approving student:', error);
    }
  };

  const handleAssignClass = async () => {
    if (!selectedUser || !selectedClassSection) return;
    
    try {
      const formData = new FormData();
      formData.append('classSectionId', selectedClassSection);
      
      await api.put(`/User/${selectedUser.id}/assign-class`, formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      fetchUsers();
      setClassAssignDialogOpen(false);
      setSelectedClassSection('');
    } catch (error) {
      console.error('Error assigning class:', error);
    }
  };

  const handleLinkParent = async () => {
    if (!selectedParent || !studentIdToLink) return;
    
    try {
      const formData = new FormData();
      formData.append('studentId', studentIdToLink);
      formData.append('parentUserId', selectedParent.id.toString());
      
      await api.post('/Student/link-parent', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      alert('Parent linked to student successfully!');
      setLinkParentDialogOpen(false);
      setStudentIdToLink('');
    } catch (error) {
      console.error('Error linking parent:', error);
      alert('Error linking parent to student');
    }
  };

  const getRoleIcon = (role: string) => {
    switch (role) {
      case 'Admin': return <AdminPanelSettings />;
      case 'Staff': return <School />;
      case 'Parent': return <FamilyRestroom />;
      default: return <People />;
    }
  };

  const getRoleColor = (role: string) => {
    switch (role) {
      case 'Admin': return 'error';
      case 'Staff': return 'primary';
      case 'Parent': return 'success';
      default: return 'default';
    }
  };

  const columns: GridColDef[] = [
    {
      field: 'avatar',
      headerName: '',
      width: 60,
      renderCell: (params) => (
        <Avatar sx={{ bgcolor: 'primary.main', width: 32, height: 32 }}>
          {params.row.firstName?.charAt(0)}{params.row.lastName?.charAt(0)}
        </Avatar>
      ),
      sortable: false,
      filterable: false,
    },
    {
      field: 'fullName',
      headerName: 'Name',
      width: 200,
      valueGetter: (params) => `${params.row.firstName} ${params.row.lastName}`,
    },
    { field: 'email', headerName: 'Email', width: 250 },
    { field: 'phoneNumber', headerName: 'Phone', width: 150 },
    {
      field: 'role',
      headerName: 'Role',
      width: 120,
      renderCell: (params) => {
        if (params.value === 'Student') {
          return (
            <Chip
              label={`Student (${params.row.class}-${params.row.section})`}
              color="info"
              size="small"
              icon={<PersonAdd />}
            />
          );
        }
        return (
          <Chip
            label={params.value}
            color={getRoleColor(params.value) as any}
            size="small"
            icon={getRoleIcon(params.value)}
          />
        );
      },
    },
    {
      field: 'status',
      headerName: 'Status',
      width: 150,
      renderCell: (params) => {
        if (!params.row.isApproved) {
          return (
            <Chip
              label="Pending"
              color="warning"
              size="small"
              icon={<Schedule />}
            />
          );
        }
        
        if (params.row.role === 'Staff' && params.row.classSectionId) {
          return (
            <Chip
              label="Approved & Assigned"
              color="success"
              size="small"
              icon={<CheckCircle />}
            />
          );
        }
        
        return (
          <Chip
            label="Approved"
            color="success"
            size="small"
            icon={<CheckCircle />}
          />
        );
      },
    },
    { field: 'createdAt', headerName: 'Created', width: 150, valueFormatter: (params) => {
      if (!params.value) return new Date().toLocaleDateString();
      const date = new Date(params.value);
      return isNaN(date.getTime()) ? new Date().toLocaleDateString() : date.toLocaleDateString();
    } },
    {
      field: 'actions',
      headerName: 'Actions',
      width: 200,
      renderCell: (params) => (
        <Box display="flex" gap={1}>
          {params.row.isApproved === false ? (
            <Button
              size="small"
              variant="contained"
              color="success"
              onClick={() => {
                if (params.row.role === 'Student') {
                  setSelectedStudent(params.row);
                  setStudentApprovalDialogOpen(true);
                } else {
                  setSelectedUser(params.row);
                  setApprovalDialogOpen(true);
                }
              }}
            >
              Approve
            </Button>
          ) : (
            <Box display="flex" gap={1}>
              {params.row.role === 'Staff' && (
                <Button
                  size="small"
                  variant="outlined"
                  onClick={() => {
                    setSelectedUser(params.row);
                    setClassAssignDialogOpen(true);
                  }}
                >
                  Assign Class
                </Button>
              )}
              {params.row.role === 'Parent' && (
                <Button
                  size="small"
                  variant="outlined"
                  color="secondary"
                  onClick={() => {
                    setSelectedParent(params.row);
                    setLinkParentDialogOpen(true);
                  }}
                >
                  Link Student
                </Button>
              )}
            </Box>
          )}
        </Box>
      ),
      sortable: false,
      filterable: false,
    },
  ];

  const filteredUsers = users.filter(user =>
    `${user.firstName} ${user.lastName}`.toLowerCase().includes(searchTerm.toLowerCase()) ||
    user.email.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const filteredPendingUsers = pendingUsers.filter(user =>
    `${user.firstName} ${user.lastName}`.toLowerCase().includes(searchTerm.toLowerCase()) ||
    user.email.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const adminUsers = filteredUsers.filter(u => u.role === 'Admin');
  const staffUsers = filteredUsers.filter(u => u.role === 'Staff');
  const parentUsers = filteredUsers.filter(u => u.role === 'Parent');

  const getTabData = () => {
    switch (selectedTab) {
      case 0: return filteredUsers;
      case 1: return filteredPendingUsers;
      case 2: return pendingStudents.map(s => ({
        id: s.id,
        firstName: s.firstName,
        lastName: s.lastName,
        email: s.parentEmail,
        role: 'Student' as any,
        isApproved: false,
        phoneNumber: s.parentContact,
        createdAt: s.createdAt,
        studentId: s.studentId,
        class: s.class,
        section: s.section
      }));
      case 3: return adminUsers;
      case 4: return staffUsers;
      case 5: return parentUsers;
      default: return filteredUsers;
    }
  };

  return (
    <Box className="animate-fade-in">
      <Box 
        sx={{ 
          mb: 4, 
          p: 3, 
          background: 'linear-gradient(135deg, #ef4444 0%, #dc2626 100%)',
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
            User Management
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Review and approve user registrations
          </Typography>
        </Box>
      </Box>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card className="stats-card" sx={{ borderRadius: 3, boxShadow: '0 10px 25px rgba(0,0,0,0.08)' }}>
            <CardContent sx={{ p: 3 }}>
              <Box display="flex" alignItems="center" gap={2}>
                <Box sx={{ background: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%)', borderRadius: '50%', p: 1.5 }}>
                  <People sx={{ color: 'white' }} />
                </Box>
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {users.length}
                  </Typography>
                  <Typography color="textSecondary">Total Users</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <AdminPanelSettings color="error" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {adminUsers.length}
                  </Typography>
                  <Typography color="textSecondary">Admins</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <School color="primary" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {staffUsers.length}
                  </Typography>
                  <Typography color="textSecondary">Staff</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <FamilyRestroom color="success" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {parentUsers.length}
                  </Typography>
                  <Typography color="textSecondary">Parents</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card className="table-container" sx={{ borderRadius: 3, boxShadow: '0 10px 25px rgba(0,0,0,0.08)' }}>
        <CardContent sx={{ p: 3 }}>
          <Box display="flex" gap={2} alignItems="center" mb={2}>
            <TextField
              placeholder="Search users..."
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
              sx={{ minWidth: 300 }}
            />
          </Box>

          <Tabs value={selectedTab} onChange={(_, v) => setSelectedTab(v)} sx={{ mb: 2 }}>
            <Tab label={`All Users (${filteredUsers.length})`} />
            <Tab label={`Pending Users (${filteredPendingUsers.length})`} />
            <Tab label={`Pending Students (${pendingStudents.length})`} />
            <Tab label={`Admins (${adminUsers.length})`} />
            <Tab label={`Staff (${staffUsers.length})`} />
            <Tab label={`Parents (${parentUsers.length})`} />
          </Tabs>

          <Box sx={{ height: 600, width: '100%' }}>
            <DataGrid
              rows={getTabData()}
              columns={columns}
              loading={loading}
              pageSizeOptions={[10, 25, 50]}
              initialState={{
                pagination: { paginationModel: { pageSize: 10 } },
              }}
              disableRowSelectionOnClick
            />
          </Box>
        </CardContent>
      </Card>

      <Dialog open={approvalDialogOpen} onClose={() => setApprovalDialogOpen(false)}>
        <DialogTitle>Approve User</DialogTitle>
        <DialogContent>
          <Typography>
            Are you sure you want to approve {selectedUser?.firstName} {selectedUser?.lastName}?
          </Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setApprovalDialogOpen(false)}>Cancel</Button>
          <Button
            variant="contained"
            color="success"
            onClick={() => selectedUser && handleApproveUser(selectedUser.id)}
          >
            Approve
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog open={studentApprovalDialogOpen} onClose={() => setStudentApprovalDialogOpen(false)}>
        <DialogTitle>Approve Student</DialogTitle>
        <DialogContent>
          <Typography>
            Are you sure you want to approve student {selectedStudent?.firstName} {selectedStudent?.lastName} (ID: {selectedStudent?.studentId})?
          </Typography>
          <Typography variant="body2" color="textSecondary" sx={{ mt: 1 }}>
            Parent will receive email and SMS notification with the student ID.
          </Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setStudentApprovalDialogOpen(false)}>Cancel</Button>
          <Button
            variant="contained"
            color="success"
            onClick={() => selectedStudent && handleApproveStudent(selectedStudent.id)}
          >
            Approve Student
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog open={classAssignDialogOpen} onClose={() => setClassAssignDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Assign Class to Staff</DialogTitle>
        <DialogContent>
          <Typography gutterBottom>
            Assign class section to {selectedUser?.firstName} {selectedUser?.lastName}
          </Typography>
          <TextField
            fullWidth
            select
            label="Class Section"
            value={selectedClassSection}
            onChange={(e) => setSelectedClassSection(e.target.value)}
            sx={{ mt: 2 }}
          >
            {classSections.map((cs) => (
              <MenuItem key={cs.id} value={cs.id}>
                Class {cs.class} - Section {cs.section}
              </MenuItem>
            ))}
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setClassAssignDialogOpen(false)}>Cancel</Button>
          <Button
            variant="contained"
            onClick={handleAssignClass}
            disabled={!selectedClassSection}
          >
            Assign
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog open={linkParentDialogOpen} onClose={() => setLinkParentDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Link Parent to Student</DialogTitle>
        <DialogContent>
          <Typography gutterBottom>
            Link {selectedParent?.firstName} {selectedParent?.lastName} to a student
          </Typography>
          <TextField
            fullWidth
            label="Student ID"
            value={studentIdToLink}
            onChange={(e) => setStudentIdToLink(e.target.value)}
            placeholder="Enter Student ID (e.g., STU01A001)"
            sx={{ mt: 2 }}
            helperText="Enter the exact Student ID to link this parent"
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setLinkParentDialogOpen(false)}>Cancel</Button>
          <Button
            variant="contained"
            onClick={handleLinkParent}
            disabled={!studentIdToLink}
          >
            Link Parent
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default Users;