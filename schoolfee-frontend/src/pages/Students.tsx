import React, { useState, useEffect, useRef } from 'react';
import {
  Box,
  Card,
  CardContent,
  Typography,
  Grid,
  Chip,
  Avatar,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  IconButton,
} from '@mui/material';
import {
  School,
  ArrowBack,
  CheckCircle,
  Pending,
} from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';
import { useLocation } from 'react-router-dom';

interface Student {
  id: number;
  studentId: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  class: number;
  section: string | null;
  classSectionId: number;
  usesBusService: boolean;
  distanceFromSchool?: number;
  parentName: string;
  parentContact: string;
  parentEmail?: string;
  admissionDate: string;
  status: string | number;
  createdAt: string;
  parentUserId?: number;
}

interface ClassSection {
  id: number;
  class: number;
  section: string;
  totalStudents: number;
}

interface ClassData {
  class: number;
  sections: { section: string; count: number; classSectionId: number }[];
  totalCount: number;
}

const Students: React.FC = () => {
  const [students, setStudents] = useState<Student[]>([]);
  const [pendingStudents, setPendingStudents] = useState<Student[]>([]);
  const [classSections, setClassSections] = useState<ClassSection[]>([]);
  const [classData, setClassData] = useState<ClassData[]>([]);
  const [selectedClassSection, setSelectedClassSection] = useState<{ class: number; section: string } | null>(null);
  const [classStudents, setClassStudents] = useState<Student[]>([]);
  const [showPendingApprovals, setShowPendingApprovals] = useState(false);
  const [loading, setLoading] = useState(true);
  const { user } = useAuth();
  const location = useLocation();
  const hasFetchedData = useRef(false);

  useEffect(() => {
    if (user && !hasFetchedData.current) {
      fetchAllData();
      hasFetchedData.current = true;
    }
    // Check if we should show pending approvals based on URL params
    const urlParams = new URLSearchParams(location.search);
    if (urlParams.get('view') === 'pending') {
      setShowPendingApprovals(true);
    }
  }, [user, location.search]);

  const fetchAllData = async () => {
    try {
      // Single consolidated API call
      const response = await api.get('/Student/consolidated');
      
      if (response.data?.success) {
        const data = response.data.data;
        setStudents(data.students || []);
        setClassSections(data.classSections || []);
        setPendingStudents(data.pendingApprovals || []);
      } else {
        // Fallback to individual API calls if consolidated fails
        const apiCalls = [
          api.get('/Student').catch(() => ({ data: { success: false, data: [] } })),
          api.get('/ClassSection').catch(() => ({ data: { success: false, data: [] } }))
        ];
        
        if (user?.role === 'Admin') {
          apiCalls.push(api.get('/Student/pending-approvals').catch(() => ({ data: { success: false, data: [] } })));
        }
        
        const results = await Promise.all(apiCalls);
        const [studentsRes, classesRes, pendingRes] = results;

        if (studentsRes.data?.success) {
          setStudents(studentsRes.data.data);
        } else if (user?.role === 'Staff' && studentsRes.data?.message?.includes('not assigned')) {
          console.warn('Staff user not assigned to any class');
          setStudents([]);
        }
        
        if (classesRes.data?.success) {
          setClassSections(classesRes.data.data);
        }
        
        if (user?.role === 'Admin' && pendingRes?.data?.success) {
          setPendingStudents(pendingRes.data.data);
        }
      }
    } catch (error) {
      console.error('Students data fetch error:', error);
      setStudents([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    generateClassData();
  }, [students]);

  const fetchStudents = async () => {
    try {
      const response = await api.get('/Student');
      if (response.data.success) {
        setStudents(response.data.data);
      }
    } catch (error) {
      console.error('Error fetching students:', error);
      setStudents([]);
    }
  };

  const fetchClassSections = async () => {
    try {
      const response = await api.get('/ClassSection');
      if (response.data.success) {
        setClassSections(response.data.data);
      }
    } catch (error) {
      console.error('Error fetching class sections:', error);
      setClassSections([]);
    } finally {
      setLoading(false);
    }
  };

  const generateClassData = () => {
    const classMap = new Map<number, ClassData>();

    // Initialize all classes 1-12 with standard sections A, B, C
    for (let i = 1; i <= 12; i++) {
      classMap.set(i, {
        class: i,
        sections: [
          { section: 'A', count: 0, classSectionId: 0 },
          { section: 'B', count: 0, classSectionId: 0 },
          { section: 'C', count: 0, classSectionId: 0 }
        ],
        totalCount: 0
      });
    }

    // Count students in each class/section
    students.forEach(student => {
      const match = student.studentId.match(/STU(\d+)([A-Z])/i);
      if (match) {
        const classNum = parseInt(match[1]);
        const section = match[2].toUpperCase();
        
        const classData = classMap.get(classNum);
        if (classData) {
          const sectionData = classData.sections.find(s => s.section === section);
          if (sectionData) {
            sectionData.count++;
            classData.totalCount++;
          }
        }
      }
    });

    setClassData(Array.from(classMap.values()));
  };

  const handleClassSectionClick = (classNum: number, section: string, event: React.MouseEvent) => {
    event.stopPropagation();
    console.log('Clicked class:', classNum, 'section:', section);
    const filteredStudents = students.filter(s => {
      const match = s.studentId.match(/STU(\d+)([A-Z])/i);
      if (match) {
        const sClass = parseInt(match[1]);
        const sSection = match[2].toUpperCase();
        return sClass === classNum && sSection === section;
      }
      return false;
    });
    console.log('Filtered students:', filteredStudents);
    setClassStudents(filteredStudents);
    setSelectedClassSection({ class: classNum, section });
  };

  const columns: GridColDef[] = [
    { field: 'studentId', headerName: 'Student ID', width: 120 },
    { field: 'firstName', headerName: 'First Name', width: 120 },
    { field: 'lastName', headerName: 'Last Name', width: 120 },
    { 
      field: 'dateOfBirth', 
      headerName: 'Date of Birth', 
      width: 120,
      valueFormatter: (params) => new Date(params.value).toLocaleDateString()
    },
    { field: 'gender', headerName: 'Gender', width: 80 },
    { 
      field: 'classSectionId', 
      headerName: 'Class Section ID', 
      width: 130,
      renderCell: (params) => {
        // Extract from database structure or use StudentId pattern
        const match = params.row.studentId.match(/STU(\d+)([A-Z])/i);
        if (match) {
          const classNum = parseInt(match[1]);
          const section = match[2].toUpperCase();
          return `${classNum}${section}`;
        }
        return params.value || 'N/A';
      }
    },

    { field: 'parentName', headerName: 'Parent Name', width: 150 },
    { field: 'parentContact', headerName: 'Parent Contact', width: 130 },
    { 
      field: 'parentEmail', 
      headerName: 'Parent Email', 
      width: 200,
      renderCell: (params) => params.value || 'Not provided'
    },
    { 
      field: 'admissionDate', 
      headerName: 'Admission Date', 
      width: 130,
      valueFormatter: (params) => new Date(params.value).toLocaleDateString()
    },
    {
      field: 'status',
      headerName: 'Status',
      width: 100,
      renderCell: (params) => {
        const isApproved = params.row.status === 2 || params.row.status === 'Approved';
        return (
          <Chip
            label={isApproved ? 'Approved' : 'Pending'}
            color={isApproved ? 'success' : 'warning'}
            size="small"
            icon={isApproved ? <CheckCircle /> : <Pending />}
          />
        );
      },
    },
    { 
      field: 'createdAt', 
      headerName: 'Created At', 
      width: 130,
      valueFormatter: (params) => new Date(params.value).toLocaleDateString()
    },

  ];

  if (selectedClassSection) {
    return (
      <Box className="animate-fade-in">
        <Box 
          sx={{ 
            mb: 4, 
            p: 3, 
            background: 'linear-gradient(135deg, #10b981 0%, #059669 100%)',
            borderRadius: 3,
            color: 'white',
            display: 'flex',
            alignItems: 'center',
          }}
        >
          <IconButton 
            onClick={() => setSelectedClassSection(null)} 
            sx={{ 
              mr: 2,
              color: 'white',
              '&:hover': {
                backgroundColor: 'rgba(255,255,255,0.1)',
              },
            }}
          >
            <ArrowBack />
          </IconButton>
          <Box>
            <Typography variant="h3" fontWeight="bold">
              Class {selectedClassSection.class} - Section {selectedClassSection.section}
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              {classStudents.length} students in this section
            </Typography>
          </Box>
        </Box>

        <Card 
          className="table-container"
          sx={{
            borderRadius: 3,
            boxShadow: '0 10px 25px rgba(0,0,0,0.08)',
          }}
        >
          <CardContent sx={{ p: 0 }}>
            <Box sx={{ height: 600, width: '100%' }}>
              <DataGrid
                rows={classStudents}
                columns={columns}
                loading={loading}
                pageSizeOptions={[10, 25, 50]}
                initialState={{
                  pagination: { paginationModel: { pageSize: 10 } },
                }}
                disableRowSelectionOnClick
                sx={{
                  border: 'none',
                  '& .MuiDataGrid-cell': {
                    borderBottom: '1px solid rgba(0,0,0,0.05)',
                  },
                  '& .MuiDataGrid-columnHeaders': {
                    backgroundColor: '#f8fafc',
                    borderBottom: '2px solid rgba(0,0,0,0.1)',
                  },
                }}
              />
            </Box>
          </CardContent>
        </Card>
      </Box>
    );
  }

  // For Staff users, show direct student list
  if (user?.role === 'Staff') {
    return (
      <Box className="animate-fade-in">
        <Box 
          sx={{ 
            mb: 4, 
            p: 3, 
            background: 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)',
            borderRadius: 3,
            color: 'white',
          }}
        >
          <Typography variant="h3" gutterBottom fontWeight="bold">
            My Students
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Students in your assigned class
          </Typography>
        </Box>

        <Card 
          className="table-container"
          sx={{
            borderRadius: 3,
            boxShadow: '0 10px 25px rgba(0,0,0,0.08)',
          }}
        >
          <CardContent sx={{ p: 0 }}>
            <Box sx={{ height: 600, width: '100%' }}>
              <DataGrid
                rows={students}
                columns={columns}
                loading={loading}
                pageSizeOptions={[10, 25, 50]}
                initialState={{
                  pagination: { paginationModel: { pageSize: 10 } },
                }}
                disableRowSelectionOnClick
                sx={{
                  border: 'none',
                  '& .MuiDataGrid-cell': {
                    borderBottom: '1px solid rgba(0,0,0,0.05)',
                  },
                  '& .MuiDataGrid-columnHeaders': {
                    backgroundColor: '#f8fafc',
                    borderBottom: '2px solid rgba(0,0,0,0.1)',
                  },
                }}
              />
            </Box>
          </CardContent>
        </Card>
      </Box>
    );
  }

  const handleApproveStudent = async (studentId: number, status: 'Approved' | 'Rejected') => {
    try {
      console.log('Approving student:', { studentId, status });
      
      const formData = new FormData();
      formData.append('StudentId', studentId.toString());
      formData.append('Status', status === 'Approved' ? '2' : '3');
      
      console.log('FormData contents:');
      for (let [key, value] of formData.entries()) {
        console.log(key, value);
      }
      
      console.log('Sending request to /Student/approve');
      const response = await api.post('/Student/approve', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });
      
      console.log('Response received:', response.data);
      
      if (response.data.success) {
        // Refresh data
        await fetchAllData();
        toast.success(`Student ${status.toLowerCase()} successfully!`);
      } else {
        console.log('Approval failed:', response.data.message);
        toast.error(`Failed to ${status.toLowerCase()} student: ${response.data.message}`);
      }
    } catch (error: any) {
      console.error('Error approving student:', error);
      console.error('Error response:', error.response?.data);
      console.error('Error status:', error.response?.status);
      toast.error(`Failed to update student status: ${error.response?.data?.message || error.message}`);
    }
  };

  // Show pending approvals view
  if (showPendingApprovals) {
    return (
      <Box className="animate-fade-in">
        <Box 
          sx={{ 
            mb: 4, 
            p: 3, 
            background: 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)',
            borderRadius: 3,
            color: 'white',
            display: 'flex',
            alignItems: 'center',
          }}
        >
          <IconButton 
            onClick={() => setShowPendingApprovals(false)} 
            sx={{ 
              mr: 2,
              color: 'white',
              '&:hover': {
                backgroundColor: 'rgba(255,255,255,0.1)',
              },
            }}
          >
            <ArrowBack />
          </IconButton>
          <Box>
            <Typography variant="h3" fontWeight="bold">
              Pending Student Approvals
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              {pendingStudents.length} students awaiting approval
            </Typography>
          </Box>
        </Box>

        <Card 
          className="table-container"
          sx={{
            borderRadius: 3,
            boxShadow: '0 10px 25px rgba(0,0,0,0.08)',
          }}
        >
          <CardContent sx={{ p: 0 }}>
            <Box sx={{ height: 600, width: '100%' }}>
              <DataGrid
                rows={pendingStudents}
                columns={[
                  ...columns,
                  {
                    field: 'actions',
                    headerName: 'Actions',
                    width: 200,
                    renderCell: (params) => (
                      <Box sx={{ display: 'flex', gap: 1 }}>
                        <Button
                          size="small"
                          variant="contained"
                          color="success"
                          onClick={() => handleApproveStudent(params.row.id, 'Approved')}
                        >
                          Approve
                        </Button>
                        <Button
                          size="small"
                          variant="contained"
                          color="error"
                          onClick={() => handleApproveStudent(params.row.id, 'Rejected')}
                        >
                          Reject
                        </Button>
                      </Box>
                    ),
                  },
                ]}
                loading={loading}
                pageSizeOptions={[10, 25, 50]}
                initialState={{
                  pagination: { paginationModel: { pageSize: 10 } },
                }}
                disableRowSelectionOnClick
                sx={{
                  border: 'none',
                  '& .MuiDataGrid-cell': {
                    borderBottom: '1px solid rgba(0,0,0,0.05)',
                  },
                  '& .MuiDataGrid-columnHeaders': {
                    backgroundColor: '#f8fafc',
                    borderBottom: '2px solid rgba(0,0,0,0.1)',
                  },
                }}
              />
            </Box>
          </CardContent>
        </Card>
      </Box>
    );
  }

  // For Admin users, show class overview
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
            Student Management
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Organize and manage students by class sections
          </Typography>
          <Typography variant="body1" sx={{ mt: 1, opacity: 0.8 }}>
            Click on any class section to view detailed student information
          </Typography>
          {user?.role === 'Admin' && pendingStudents.length > 0 && (
            <Button
              variant="contained"
              color="warning"
              onClick={() => setShowPendingApprovals(true)}
              sx={{ mt: 2, bgcolor: 'rgba(255,255,255,0.2)', '&:hover': { bgcolor: 'rgba(255,255,255,0.3)' } }}
            >
              View Pending Approvals ({pendingStudents.length})
            </Button>
          )}
        </Box>
      </Box>

      {loading ? (
        <Typography>Loading...</Typography>
      ) : (
        <Grid container spacing={3}>
          {classData.map((classInfo) => (
            <Grid item xs={12} sm={6} md={4} lg={3} key={classInfo.class}>
              <Card 
                className="dashboard-card"
                sx={{ 
                  height: '100%',
                  borderRadius: 3,
                  background: 'linear-gradient(135deg, #ffffff 0%, #f8fafc 100%)',
                  border: '1px solid rgba(0,0,0,0.05)',
                  position: 'relative',
                  overflow: 'hidden',
                  '&:hover': { 
                    transform: 'translateY(-8px)',
                    boxShadow: '0 20px 40px rgba(0,0,0,0.15)',
                  },
                  '&::before': {
                    content: '""',
                    position: 'absolute',
                    top: 0,
                    left: 0,
                    right: 0,
                    height: '4px',
                    background: 'linear-gradient(90deg, #1e3a8a, #3b82f6)',
                  },
                }}
              >
                <CardContent sx={{ p: 3 }}>
                  <Box display="flex" alignItems="center" mb={3}>
                    <Box
                      sx={{
                        background: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%)',
                        borderRadius: '50%',
                        p: 1.5,
                        mr: 2,
                        boxShadow: '0 8px 24px rgba(30, 58, 138, 0.3)',
                      }}
                    >
                      <School sx={{ color: 'white', fontSize: '1.5rem' }} />
                    </Box>
                    <Box>
                      <Typography variant="h5" fontWeight="bold" color="text.primary">
                        Class {classInfo.class}
                      </Typography>
                      <Typography variant="body2" color="text.secondary">
                        {classInfo.totalCount} students
                      </Typography>
                    </Box>
                  </Box>

                  <Box>
                    {classInfo.sections.length > 0 ? (
                      classInfo.sections.map((sectionInfo) => (
                        <Chip
                          key={sectionInfo.section}
                          label={`Section ${sectionInfo.section}: ${sectionInfo.count} students`}
                          variant="outlined"
                          size="medium"
                          sx={{ 
                            mr: 1, 
                            mb: 1,
                            borderRadius: 2,
                            fontWeight: 600,
                            '&:hover': {
                              backgroundColor: 'primary.50',
                              borderColor: 'primary.main',
                              transform: 'scale(1.05)',
                            },
                            transition: 'all 0.2s ease',
                          }}
                          onClick={(e) => {
                            handleClassSectionClick(classInfo.class, sectionInfo.section, e);
                          }}
                          clickable
                        />
                      ))
                    ) : (
                      <Typography variant="body2" color="text.secondary" sx={{ fontStyle: 'italic' }}>
                        No sections available
                      </Typography>
                    )}
                  </Box>
                </CardContent>
              </Card>
          </Grid>
        ))}
        </Grid>
      )}
    </Box>
  );
};

export default Students;