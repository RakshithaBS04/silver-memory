import React, { useState, useEffect } from 'react';
import {
  Box,
  Card,
  CardContent,
  Typography,
  Button,
  Grid,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  IconButton,
  Chip,
} from '@mui/material';
import { Add, Edit, Delete, School, People } from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import api from '../services/api';

interface ClassSection {
  id: number;
  class: number;
  section: string;
  totalStudents: number;
  classTeacher?: string;
}

const ClassSections: React.FC = () => {
  const [classSections, setClassSections] = useState<ClassSection[]>([]);
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingSection, setEditingSection] = useState<ClassSection | null>(null);
  const [formData, setFormData] = useState({
    class: '',
    section: '',
  });

  useEffect(() => {
    fetchClassSections();
  }, []);

  const fetchClassSections = async () => {
    try {
      const response = await api.get('/ClassSection');
      if (response.data.success) {
        // Fetch staff assignments for each class section
        const sectionsWithStaff = await Promise.all(
          response.data.data.map(async (section: any) => {
            try {
              const staffResponse = await api.get(`/User/staff/by-class-section/${section.id}`);
              const assignedStaff = staffResponse.data.success && staffResponse.data.data.length > 0 
                ? `${staffResponse.data.data[0].firstName} ${staffResponse.data.data[0].lastName}`
                : null;
              return {
                ...section,
                classTeacher: assignedStaff
              };
            } catch (error) {
              return {
                ...section,
                classTeacher: null
              };
            }
          })
        );
        setClassSections(sectionsWithStaff);
      }
    } catch (error) {
      console.error('Error fetching class sections:', error);
      setClassSections([]);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateOrUpdate = async () => {
    try {
      const formDataObj = new FormData();
      formDataObj.append('class', formData.class);
      formDataObj.append('section', formData.section);

      if (editingSection) {
        await api.put(`/ClassSection/${editingSection.id}`, formDataObj, {
          headers: { 'Content-Type': 'multipart/form-data' }
        });
      } else {
        await api.post('/ClassSection', formDataObj, {
          headers: { 'Content-Type': 'multipart/form-data' }
        });
      }

      setDialogOpen(false);
      setEditingSection(null);
      setFormData({ class: '', section: '' });
      fetchClassSections();
    } catch (error) {
      console.error('Error saving class section:', error);
    }
  };

  const handleEdit = (section: ClassSection) => {
    setEditingSection(section);
    setFormData({
      class: section.class.toString(),
      section: section.section,
    });
    setDialogOpen(true);
  };

  const handleDelete = async (id: number) => {
    try {
      await api.delete(`/ClassSection/${id}`);
      fetchClassSections();
    } catch (error) {
      console.error('Error deleting class section:', error);
    }
  };

  const handleUpdateStudentCount = async (id: number) => {
    try {
      await api.put(`/ClassSection/${id}/update-student-count`);
      fetchClassSections();
    } catch (error) {
      console.error('Error updating student count:', error);
    }
  };

  const columns: GridColDef[] = [
    { field: 'id', headerName: 'ID', width: 80 },
    { 
      field: 'class', 
      headerName: 'Class', 
      width: 100,
      renderCell: (params) => `Class ${params.value}`,
    },
    { field: 'section', headerName: 'Section', width: 100 },
    { 
      field: 'totalStudents', 
      headerName: 'Total Students', 
      width: 150,
      renderCell: (params) => (
        <Chip
          label={`${params.value || 0} Students`}
          color="primary"
          size="small"
        />
      ),
    },
    { field: 'classTeacher', headerName: 'Class Teacher', width: 200, renderCell: (params) => params.value || 'Not Assigned' },
    {
      field: 'actions',
      headerName: 'Actions',
      width: 200,
      renderCell: (params) => (
        <Box>
          <IconButton size="small" onClick={() => handleEdit(params.row)}>
            <Edit />
          </IconButton>
          <IconButton size="small" onClick={() => handleDelete(params.row.id)}>
            <Delete />
          </IconButton>
          <Button
            size="small"
            variant="outlined"
            onClick={() => handleUpdateStudentCount(params.row.id)}
            sx={{ ml: 1 }}
          >
            Update Count
          </Button>
        </Box>
      ),
      sortable: false,
      filterable: false,
    },
  ];

  const totalSections = classSections.length;
  const totalStudents = classSections.reduce((sum, section) => sum + section.totalStudents, 0);
  const averageStudents = totalSections > 0 ? Math.round(totalStudents / totalSections) : 0;

  return (
    <Box className="animate-fade-in">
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
        <Box sx={{ position: 'relative', zIndex: 1, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Box>
            <Typography variant="h3" gutterBottom fontWeight="bold">
              Class & Section Management
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              Manage school classes, sections, and capacity
            </Typography>
          </Box>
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
            Add Class Section
          </Button>
        </Box>
      </Box>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <School color="primary" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {totalSections}
                  </Typography>
                  <Typography color="textSecondary">Total Sections</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <People color="success" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {totalStudents}
                  </Typography>
                  <Typography color="textSecondary">Total Students</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <People color="info" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {averageStudents}
                  </Typography>
                  <Typography color="textSecondary">Avg Students/Section</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <School color="warning" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {classSections.filter(s => s.classTeacher).length}
                  </Typography>
                  <Typography color="textSecondary">Assigned Teachers</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card>
        <CardContent>
          <Box sx={{ height: 600, width: '100%' }}>
            <DataGrid
              rows={classSections}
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

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>
          {editingSection ? 'Edit Class Section' : 'Add Class Section'}
        </DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Class"
                type="number"
                value={formData.class}
                onChange={(e) => setFormData({ ...formData, class: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                label="Section"
                value={formData.section}
                onChange={(e) => setFormData({ ...formData, section: e.target.value })}
              />
            </Grid>

          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleCreateOrUpdate}>
            {editingSection ? 'Update' : 'Create'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default ClassSections;