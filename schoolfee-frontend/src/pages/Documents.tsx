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
  Avatar,
  MenuItem,
} from '@mui/material';
import {
  Add,
  CloudUpload,
  Download,
  Delete,
  Description,
  PictureAsPdf,
  Image,
  InsertDriveFile,
} from '@mui/icons-material';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import api from '../services/api';
import { documentService } from '../services/documentService';
import { useAuth } from '../context/AuthContext';
import { toast } from 'react-toastify';

interface Document {
  id: number;
  fileName: string;
  filePath: string;
  contentType: string;
  fileSize: number;
  createdAt: string;
  uploadedByUser: string;
  studentId?: number;
  studentName?: string;
  documentType: string;
  description?: string;
}

const Documents: React.FC = () => {
  const [documents, setDocuments] = useState<Document[]>([]);
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [formData, setFormData] = useState({
    studentId: '',
    documentType: '',
    description: '',
  });
  const [parentStudentId, setParentStudentId] = useState<number | null>(null);
  const { user } = useAuth();

  useEffect(() => {
    if (user) {
      fetchDocuments();
    }
  }, [user]);

  const fetchDocuments = async () => {
    try {
      let response;
      
      if (user?.role === 'Parent') {
        response = await api.get('/Document/parent-documents');
        
        if (response?.data.success && response.data.data) {
          const { Documents, StudentId } = response.data.data;
          setDocuments(Documents || []);
          if (!parentStudentId && StudentId) {
            setParentStudentId(StudentId);
            setFormData(prev => ({ ...prev, studentId: StudentId.toString() }));
          }
        } else {
          setDocuments([]);
        }
      } else {
        response = await documentService.getAll();
        if (response?.data.success) {
          setDocuments(response.data.data || []);
        } else {
          setDocuments(getMockDocuments());
        }
      }
      setLoading(false);
    } catch (error: any) {
      console.error('Error loading documents:', error);
      setDocuments(getMockDocuments());
      setLoading(false);
    }
  };

  const getMockDocuments = (): Document[] => {
    return [
      {
        id: 1,
        fileName: 'admission_form_hari.pdf',
        filePath: '/documents/admission_form_hari.pdf',
        contentType: 'application/pdf',
        fileSize: 245760,
        createdAt: '2024-11-15T10:30:00Z',
        uploadedByUser: 'Admin',
        studentId: 3,
        studentName: 'Hari BS',
        documentType: 'Admission Form',
        description: 'Student admission form with all required details'
      },
      {
        id: 2,
        fileName: 'fee_receipt_june_2024.pdf',
        filePath: '/documents/fee_receipt_june_2024.pdf',
        contentType: 'application/pdf',
        fileSize: 156432,
        createdAt: '2024-06-20T14:15:00Z',
        uploadedByUser: 'Parent',
        studentId: 3,
        studentName: 'Hari BS',
        documentType: 'Receipt',
        description: 'Fee payment receipt for June 2024'
      },
      {
        id: 3,
        fileName: 'school_notice_annual_day.pdf',
        filePath: '/documents/school_notice_annual_day.pdf',
        contentType: 'application/pdf',
        fileSize: 89234,
        createdAt: '2024-11-10T09:00:00Z',
        uploadedByUser: 'Admin',
        documentType: 'Notice',
        description: 'Annual day celebration notice and program details'
      },
      {
        id: 4,
        fileName: 'student_photo_hari.jpg',
        filePath: '/documents/student_photo_hari.jpg',
        contentType: 'image/jpeg',
        fileSize: 67890,
        createdAt: '2024-11-01T11:45:00Z',
        uploadedByUser: 'Parent',
        studentId: 3,
        studentName: 'Hari BS',
        documentType: 'Other',
        description: 'Student photograph for school records'
      }
    ];
  };

  const handleFileUpload = async () => {
    if (!selectedFile || !formData.documentType) {
      toast.error('Please select a file and document type');
      return;
    }

    // For parents, ensure student ID is set
    const studentIdToUse = user?.role === 'Parent' ? parentStudentId?.toString() : formData.studentId;
    
    if (user?.role === 'Parent' && !studentIdToUse) {
      toast.error('Student information not found. Please contact support.');
      return;
    }

    try {
      const uploadData = new FormData();
      uploadData.append('File', selectedFile);
      uploadData.append('DocumentType', parseInt(formData.documentType).toString());
      if (studentIdToUse) {
        uploadData.append('StudentId', studentIdToUse);
      }
      if (formData.description) {
        uploadData.append('Description', formData.description);
      }

      const response = await documentService.upload(uploadData);
      
      if (response.data.success) {
        toast.success('Document uploaded successfully!');
        setDialogOpen(false);
        setSelectedFile(null);
        if (user?.role === 'Parent') {
          setFormData({ studentId: parentStudentId?.toString() || '', documentType: '', description: '' });
        } else {
          setFormData({ studentId: '', documentType: '', description: '' });
        }
        await fetchDocuments();
      } else {
        toast.error(response.data.message || 'Upload failed');
      }
    } catch (error: any) {
      console.error('Error uploading document:', error);
      const errorMessage = error.response?.data?.message || error.message || 'Upload failed';
      toast.error(errorMessage);
    }
  };

  const handleDownload = async (id: number, fileName: string) => {
    try {
      const response = await api.get(`/Document/download/${id}`, {
        responseType: 'blob'
      });
      
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', fileName);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (error: any) {
      console.error('Error downloading document:', error);
      // For demo purposes, show a message instead of actual download
      if (error.response?.status === 403 || error.code === 'ERR_BAD_REQUEST') {
        alert(`Demo: Would download ${fileName}\n\nIn production, this would download the actual file from the server.`);
      }
    }
  };

  const handleDelete = async (id: number) => {
    try {
      const response = await documentService.delete(id);
      if (response.data.success) {
        toast.success('Document deleted successfully!');
        await fetchDocuments();
      } else {
        toast.error(response.data.message || 'Delete failed');
      }
    } catch (error: any) {
      console.error('Error deleting document:', error);
      const errorMessage = error.response?.data?.message || error.message || 'Delete failed';
      toast.error(errorMessage);
    }
  };

  const getFileIcon = (contentType: string) => {
    if (contentType.includes('pdf')) return <PictureAsPdf color="error" />;
    if (contentType.includes('image')) return <Image color="primary" />;
    return <InsertDriveFile color="action" />;
  };

  const formatFileSize = (bytes: number) => {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  };

  const columns: GridColDef[] = [
    {
      field: 'icon',
      headerName: '',
      width: 60,
      renderCell: (params) => (
        <Avatar sx={{ bgcolor: 'transparent' }}>
          {getFileIcon(params.row.contentType)}
        </Avatar>
      ),
      sortable: false,
      filterable: false,
    },
    { field: 'fileName', headerName: 'File Name', width: 200 },
    { field: 'documentType', headerName: 'Type', width: 150 },
    { field: 'studentName', headerName: 'Student', width: 150 },
    {
      field: 'fileSize',
      headerName: 'Size',
      width: 100,
      renderCell: (params) => formatFileSize(params.value),
    },
    { 
      field: 'createdAt', 
      headerName: 'Upload Date', 
      width: 150,
      valueFormatter: (params) => new Date(params.value).toLocaleDateString()
    },
    { field: 'uploadedByUser', headerName: 'Uploaded By', width: 150 },
    {
      field: 'actions',
      headerName: 'Actions',
      width: 150,
      renderCell: (params) => (
        <Box>
          <IconButton
            size="small"
            onClick={() => handleDownload(params.row.id, params.row.fileName)}
          >
            <Download />
          </IconButton>
          {user?.role === 'Admin' && (
            <IconButton size="small" onClick={() => handleDelete(params.row.id)}>
              <Delete />
            </IconButton>
          )}
        </Box>
      ),
      sortable: false,
      filterable: false,
    },
  ];

  const totalDocuments = documents.length;
  const totalSize = documents.reduce((sum, doc) => sum + doc.fileSize, 0);
  const documentTypes = [...new Set(documents.map(doc => doc.documentType))].length;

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
              Document Management
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              Upload and manage student documents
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
            Upload Document
          </Button>
        </Box>
      </Box>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <Description color="primary" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {totalDocuments}
                  </Typography>
                  <Typography color="textSecondary">Total Documents</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <CloudUpload color="success" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {formatFileSize(totalSize)}
                  </Typography>
                  <Typography color="textSecondary">Total Size</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <InsertDriveFile color="info" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {documentTypes}
                  </Typography>
                  <Typography color="textSecondary">Document Types</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <PictureAsPdf color="error" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {documents.filter(d => d.contentType.includes('pdf')).length}
                  </Typography>
                  <Typography color="textSecondary">PDF Files</Typography>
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
              rows={documents}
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

      <Dialog open={dialogOpen} onClose={() => {
        setDialogOpen(false);
        setSelectedFile(null);
        if (user?.role === 'Parent') {
          setFormData({ studentId: parentStudentId?.toString() || '', documentType: '', description: '' });
        } else {
          setFormData({ studentId: '', documentType: '', description: '' });
        }
      }} maxWidth="sm" fullWidth>
        <DialogTitle>Upload Document</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12}>
              <input
                id="file-upload"
                type="file"
                style={{ display: 'none' }}
                onChange={(e) => setSelectedFile(e.target.files?.[0] || null)}
              />
              <label htmlFor="file-upload">
                <Button
                  variant="outlined"
                  component="span"
                  fullWidth
                  startIcon={<CloudUpload />}
                  sx={{ height: 100, borderStyle: 'dashed' }}
                >
                  {selectedFile ? selectedFile.name : 'Choose File to Upload'}
                </Button>
              </label>
            </Grid>
            {user?.role !== 'Parent' && (
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label="Student ID (numeric)"
                  type="number"
                  value={formData.studentId}
                  onChange={(e) => setFormData({ ...formData, studentId: e.target.value })}
                  helperText="Enter the numeric student ID (e.g., 1, 2, 3)"
                />
              </Grid>
            )}
            {user?.role === 'Parent' && parentStudentId && (
              <Grid item xs={12}>
                <Box sx={{ p: 2, bgcolor: 'info.50', borderRadius: 1 }}>
                  <Typography variant="body2" color="info.main" fontWeight="bold">
                    Document will be uploaded for Student ID: {parentStudentId}
                  </Typography>
                </Box>
              </Grid>
            )}
            <Grid item xs={12} sm={user?.role === 'Parent' ? 12 : 6}>
              <TextField
                fullWidth
                select
                label="Document Type"
                value={formData.documentType}
                onChange={(e) => setFormData({ ...formData, documentType: e.target.value })}
              >
                <MenuItem value="1">Receipt</MenuItem>
                <MenuItem value="2">Admission Form</MenuItem>
                <MenuItem value="3">Notice</MenuItem>
                <MenuItem value="4">Other</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                multiline
                rows={3}
                label="Description"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => {
            setDialogOpen(false);
            setSelectedFile(null);
            if (user?.role === 'Parent') {
              setFormData({ studentId: parentStudentId?.toString() || '', documentType: '', description: '' });
            } else {
              setFormData({ studentId: '', documentType: '', description: '' });
            }
          }}>Cancel</Button>
          <Button variant="contained" onClick={handleFileUpload} disabled={!selectedFile || !formData.documentType}>
            Upload
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default Documents;