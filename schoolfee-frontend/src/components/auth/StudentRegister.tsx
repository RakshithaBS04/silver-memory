import React, { useState } from 'react';
import {Box,Card,CardContent,TextField,Button,Typography,Alert,Container,Avatar,Link,Grid,Paper,MenuItem,FormControl,InputLabel,Select,Divider,useTheme,useMediaQuery,} from '@mui/material';
import { School, PersonAdd, Email,Phone,Person,SchoolOutlined,FamilyRestroomOutlined,CalendarTodayOutlined,LocationOnOutlined} from '@mui/icons-material';
import { toast } from 'react-toastify';
import api from '../../services/api';
import { useNavigate } from 'react-router-dom';

// Helper functions matching backend AgeValidator logic
const isAgeAppropriateForClass = (age: number, classLevel: number): boolean => {
  switch (classLevel) {
    case 1: return age >= 5 && age <= 7;
    case 2: return age >= 6 && age <= 8;
    case 3: return age >= 7 && age <= 9;
    case 4: return age >= 8 && age <= 10;
    case 5: return age >= 9 && age <= 11;
    case 6: return age >= 10 && age <= 12;
    case 7: return age >= 11 && age <= 13;
    case 8: return age >= 12 && age <= 14;
    case 9: return age >= 13 && age <= 15;
    case 10: return age >= 14 && age <= 16;
    case 11: return age >= 15 && age <= 17;
    case 12: return age >= 16 && age <= 18;
    default: return false;
  }
};

const getExpectedAgeRange = (classLevel: number): string => {
  switch (classLevel) {
    case 1: return '5-7 years';
    case 2: return '6-8 years';
    case 3: return '7-9 years';
    case 4: return '8-10 years';
    case 5: return '9-11 years';
    case 6: return '10-12 years';
    case 7: return '11-13 years';
    case 8: return '12-14 years';
    case 9: return '13-15 years';
    case 10: return '14-16 years';
    case 11: return '15-17 years';
    case 12: return '16-18 years';
    default: return 'Invalid class';
  }
};

const StudentRegister: React.FC = () => {
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    gender: '',
    class: '',
    section: '',
    usesBusService: false,
    distanceFromSchool: '',
    parentName: '',
    parentContact: '',
    parentEmail: '',
    admissionDate: new Date().toISOString().split('T')[0],
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const navigate = useNavigate();
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {};

    if (!formData.firstName.trim()) newErrors.firstName = 'First name is required';
    if (!formData.lastName.trim()) newErrors.lastName = 'Last name is required';
    
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(formData.parentEmail)) newErrors.parentEmail = 'Please enter a valid parent email';
    
    const phoneRegex = /^[0-9]{10}$/;
    if (!phoneRegex.test(formData.parentContact)) newErrors.parentContact = 'Parent contact must be 10 digits';
    
    if (!formData.dateOfBirth) newErrors.dateOfBirth = 'Date of birth is required';
    else {
      const birthDate = new Date(formData.dateOfBirth);
      const today = new Date();
      let age = today.getFullYear() - birthDate.getFullYear();
      if (birthDate > new Date(today.getFullYear() - age, today.getMonth(), today.getDate())) {
        age--;
      }
      
      if (formData.class) {
        const classNum = parseInt(formData.class);
        const isAgeAppropriate = isAgeAppropriateForClass(age, classNum);
        
        if (!isAgeAppropriate) {
          const expectedRange = getExpectedAgeRange(classNum);
          newErrors.dateOfBirth = `Student age (${age} years) is not appropriate for Class ${classNum}. Expected age range: ${expectedRange}`;
        }
      }
    }
    
    if (!formData.gender) newErrors.gender = 'Please select gender';
    if (!formData.parentName.trim()) newErrors.parentName = 'Parent name is required';
    
    if (formData.usesBusService && (!formData.distanceFromSchool || parseFloat(formData.distanceFromSchool) <= 0)) {
      newErrors.distanceFromSchool = 'Distance is required when bus service is selected';
    }
    
    const classNum = parseInt(formData.class);
    if (!classNum || classNum < 1 || classNum > 12) {
      newErrors.class = 'Class must be between 1 and 12';
    } else if (formData.dateOfBirth) {
      const birthDate = new Date(formData.dateOfBirth);
      const today = new Date();
      let age = today.getFullYear() - birthDate.getFullYear();
      if (birthDate > new Date(today.getFullYear() - age, today.getMonth(), today.getDate())) {
        age--;
      }
      
      const isAgeAppropriate = isAgeAppropriateForClass(age, classNum);
      
      if (!isAgeAppropriate) {
        const expectedRange = getExpectedAgeRange(classNum);
        newErrors.class = `Class ${classNum} is not appropriate for age ${age}. Expected age range: ${expectedRange}`;
      }
    }
    
    if (!formData.section.trim()) newErrors.section = 'Section is required';

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    setSuccess('');

    console.log('Form data before validation:', formData);

    if (!validateForm()) {
      console.log('Validation failed:', errors);
      toast.error('Please fix the validation errors');
      setLoading(false);
      return;
    }

    try {
      const formDataObj = new FormData();
      Object.entries(formData).forEach(([key, value]) => {
        console.log(`Appending ${key}:`, value);
        formDataObj.append(key, value.toString());
      });

      console.log('Sending request to /Student/register');
      const response = await api.post('/Student/register', formDataObj, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });

      console.log('Response received:', response.data);

      if (response.data.success) {
        toast.success('Student registration successful! Please wait for admin approval.');
        setSuccess('Student registration successful! Please wait for admin approval.');
        setTimeout(() => navigate('/login'), 3000);
      } else {
        console.log('Registration failed:', response.data.message);
        toast.error(response.data.message || 'Registration failed');
        setError(response.data.message || 'Registration failed');
      }
    } catch (err: any) {
      console.error('Registration error:', err);
      console.error('Error response:', err.response?.data);
      toast.error(err.response?.data?.message || 'Registration failed');
      setError(err.response?.data?.message || 'Registration failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        background: {
          xs: 'linear-gradient(135deg, #10b981 0%, #059669 50%, #047857 100%)',
          md: 'linear-gradient(135deg, #0f172a 0%, #1e293b 50%, #334155 100%)',
        },
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        p: { xs: 1, sm: 2 },
        position: 'relative',
        overflow: 'hidden',
        '&::before': {
          content: '""',
          position: 'absolute',
          top: 0,
          left: 0,
          right: 0,
          bottom: 0,
          background: 'url("data:image/svg+xml,%3Csvg width="60" height="60" viewBox="0 0 60 60" xmlns="http://www.w3.org/2000/svg"%3E%3Cg fill="none" fill-rule="evenodd"%3E%3Cg fill="%23ffffff" fill-opacity="0.03"%3E%3Ccircle cx="30" cy="30" r="4"/%3E%3C/g%3E%3C/g%3E%3C/svg%3E")',
          zIndex: 0,
        },
      }}
    >
      <Container maxWidth="lg" sx={{ position: 'relative', zIndex: 1 }}>
        <Grid container spacing={0} sx={{ minHeight: { xs: 'auto', md: '90vh' } }}>
          <Grid item xs={12} md={6}>
            <Paper
              elevation={0}
              sx={{
                height: { xs: 'auto', md: '100%' },
                background: 'linear-gradient(135deg, #10b981 0%, #059669 50%, #047857 100%)',
                display: 'flex',
                flexDirection: 'column',
                justifyContent: 'center',
                alignItems: 'center',
                color: 'white',
                p: { xs: 3, sm: 4, md: 5 },
                borderRadius: { xs: '20px 20px 0 0', md: '20px 0 0 20px' },
                position: 'relative',
                overflow: 'hidden',
                '&::before': {
                  content: '""',
                  position: 'absolute',
                  top: '-50%',
                  right: '-50%',
                  width: '200%',
                  height: '200%',
                  background: 'radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%)',
                  animation: 'pulse 4s ease-in-out infinite',
                },
                '@keyframes pulse': {
                  '0%, 100%': { opacity: 1, transform: 'scale(1)' },
                  '50%': { opacity: 0.8, transform: 'scale(1.05)' },
                },
              }}
            >
              <Box sx={{ position: 'relative', zIndex: 2, textAlign: 'center' }}>
                <Box
                  sx={{
                    background: 'rgba(255,255,255,0.15)',
                    borderRadius: '50%',
                    p: 3,
                    mb: 3,
                    display: 'inline-flex',
                    backdropFilter: 'blur(10px)',
                  }}
                >
                  <SchoolOutlined sx={{ fontSize: { xs: 60, md: 80 } }} />
                </Box>
                <Typography 
                  variant={isMobile ? 'h4' : 'h2'} 
                  component="h1" 
                  gutterBottom 
                  fontWeight="bold"
                  sx={{ mb: 2 }}
                >
                  Student Registration
                </Typography>
                <Typography 
                  variant={isMobile ? 'body1' : 'h6'} 
                  textAlign="center" 
                  sx={{ opacity: 0.95, mb: 3, fontWeight: 500 }}
                >
                  Join our school community
                </Typography>
                
                {/* Student features */}
                <Box sx={{ mt: 4, display: { xs: 'none', md: 'block' } }}>
                  <Grid container spacing={3}>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <FamilyRestroomOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Family Connect
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <CalendarTodayOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Academic Calendar
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <LocationOnOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Bus Service
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <School sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Quality Education
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>
                </Box>
              </Box>
            </Paper>
          </Grid>
          <Grid item xs={12} md={6}>
            <Paper
              elevation={0}
              sx={{
                height: { xs: 'auto', md: '100%' },
                display: 'flex',
                flexDirection: 'column',
                justifyContent: 'center',
                p: { xs: 3, sm: 4 },
                borderRadius: { xs: '0 0 20px 20px', md: '0 20px 20px 0' },
                background: 'rgba(255, 255, 255, 0.98)',
                backdropFilter: 'blur(20px)',
                overflow: 'auto',
                maxHeight: { md: '100%' },
              }}
            >
              <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', mb: 3 }}>
                <Avatar 
                  sx={{ 
                    m: 1, 
                    bgcolor: 'success.main',
                    width: 56,
                    height: 56,
                    boxShadow: '0 8px 32px rgba(16, 185, 129, 0.3)',
                  }}
                >
                  <PersonAdd sx={{ fontSize: 28 }} />
                </Avatar>
                <Typography component="h1" variant="h4" fontWeight="bold" sx={{ mt: 2 }}>
                  Student Registration
                </Typography>
                <Typography variant="body1" color="text.secondary" sx={{ mt: 1, textAlign: 'center' }}>
                  Begin your academic journey with us
                </Typography>
              </Box>

              {error && (
                <Alert 
                  severity="error" 
                  sx={{ 
                    mb: 2,
                    borderRadius: 2,
                    '& .MuiAlert-icon': {
                      fontSize: '1.2rem',
                    },
                  }}
                >
                  {error}
                </Alert>
              )}

              {success && (
                <Alert 
                  severity="success" 
                  sx={{ 
                    mb: 2,
                    borderRadius: 2,
                    '& .MuiAlert-icon': {
                      fontSize: '1.2rem',
                    },
                  }}
                >
                  {success}
                </Alert>
              )}

              <Box component="form" onSubmit={handleSubmit} sx={{ mt: 1 }}>
                <Grid container spacing={2}>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="firstName"
                      label="First Name"
                      value={formData.firstName}
                      onChange={handleChange}
                      error={!!errors.firstName}
                      helperText={errors.firstName}
                      InputProps={{
                        startAdornment: (
                          <Person sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="lastName"
                      label="Last Name"
                      value={formData.lastName}
                      onChange={handleChange}
                      error={!!errors.lastName}
                      helperText={errors.lastName}
                      InputProps={{
                        startAdornment: (
                          <Person sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="parentName"
                      label="Parent Name"
                      value={formData.parentName}
                      onChange={handleChange}
                      error={!!errors.parentName}
                      helperText={errors.parentName}
                      InputProps={{
                        startAdornment: (
                          <FamilyRestroomOutlined sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="parentContact"
                      label="Parent Contact"
                      value={formData.parentContact}
                      onChange={handleChange}
                      error={!!errors.parentContact}
                      helperText={errors.parentContact}
                      InputProps={{
                        startAdornment: (
                          <Phone sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="parentEmail"
                      label="Parent Email"
                      type="email"
                      value={formData.parentEmail}
                      onChange={handleChange}
                      error={!!errors.parentEmail}
                      helperText={errors.parentEmail}
                      InputProps={{
                        startAdornment: (
                          <Email sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="dateOfBirth"
                      label="Date of Birth"
                      type="date"
                      value={formData.dateOfBirth}
                      onChange={handleChange}
                      InputLabelProps={{ shrink: true }}
                      error={!!errors.dateOfBirth}
                      helperText={errors.dateOfBirth}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <FormControl fullWidth required error={!!errors.gender}>
                      <InputLabel id="gender-label">Gender</InputLabel>
                      <Select
                        labelId="gender-label"
                        id="gender-select"
                        name="gender"
                        value={formData.gender}
                        label="Gender"
                        onChange={(e) => setFormData({ ...formData, gender: e.target.value })}
                      >
                        <MenuItem value="Male">Male</MenuItem>
                        <MenuItem value="Female">Female</MenuItem>
                        <MenuItem value="Other">Other</MenuItem>
                      </Select>
                    </FormControl>
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <FormControl fullWidth>
                      <InputLabel id="bus-service-label">Bus Service</InputLabel>
                      <Select
                        labelId="bus-service-label"
                        id="bus-service-select"
                        name="usesBusService"
                        value={formData.usesBusService ? 'yes' : 'no'}
                        label="Bus Service"
                        onChange={(e) => {
                          const useBus = e.target.value === 'yes';
                          setFormData({ 
                            ...formData, 
                            usesBusService: useBus,
                            distanceFromSchool: useBus ? formData.distanceFromSchool : '0'
                          });
                        }}
                      >
                        <MenuItem value="no">No</MenuItem>
                        <MenuItem value="yes">Yes</MenuItem>
                      </Select>
                    </FormControl>
                  </Grid>
                  {formData.usesBusService && (
                    <Grid item xs={12} sm={6}>
                      <TextField
                        required
                        fullWidth
                        name="distanceFromSchool"
                        label="Distance from School (km)"
                        type="number"
                        value={formData.distanceFromSchool}
                        onChange={handleChange}
                        error={!!errors.distanceFromSchool}
                        helperText={errors.distanceFromSchool}
                        inputProps={{ min: 0, max: 100, step: 0.1 }}
                      />
                    </Grid>
                  )}
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="admissionDate"
                      label="Admission Date"
                      type="date"
                      value={formData.admissionDate}
                      onChange={handleChange}
                      InputLabelProps={{ shrink: true }}
                      error={!!errors.admissionDate}
                      helperText={errors.admissionDate}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="class"
                      label="Class"
                      type="number"
                      value={formData.class}
                      onChange={handleChange}
                      error={!!errors.class}
                      helperText={errors.class}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="section"
                      label="Section"
                      value={formData.section}
                      onChange={handleChange}
                      error={!!errors.section}
                      helperText={errors.section}
                    />
                  </Grid>
                </Grid>
                <Button
                  type="submit"
                  fullWidth
                  variant="contained"
                  disabled={loading}
                  sx={{
                    mt: 3,
                    mb: 3,
                    py: 1.8,
                    fontSize: '1.1rem',
                    fontWeight: 'bold',
                    borderRadius: 3,
                    background: 'linear-gradient(135deg, #10b981 0%, #059669 100%)',
                    boxShadow: '0 8px 32px rgba(16, 185, 129, 0.3)',
                    '&:hover': {
                      background: 'linear-gradient(135deg, #059669 0%, #047857 100%)',
                      boxShadow: '0 12px 40px rgba(16, 185, 129, 0.4)',
                    },
                    '&:disabled': {
                      background: 'rgba(0, 0, 0, 0.12)',
                    },
                  }}
                >
                  {loading ? 'Registering...' : 'Register as Student'}
                </Button>
                
                <Divider sx={{ my: 2 }}>
                  <Typography variant="body2" color="text.secondary">
                    Other Options
                  </Typography>
                </Divider>
                
                <Grid container spacing={2}>
                  <Grid item xs={12} sm={6}>
                    <Button
                      fullWidth
                      variant="outlined"
                      href="/register"
                      sx={{
                        py: 1.2,
                        borderRadius: 2,
                        borderColor: 'secondary.main',
                        color: 'secondary.main',
                        '&:hover': {
                          borderColor: 'secondary.dark',
                          backgroundColor: 'secondary.50',
                        },
                      }}
                    >
                      Staff/Parent Register
                    </Button>
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <Button
                      fullWidth
                      variant="outlined"
                      href="/login"
                      sx={{
                        py: 1.2,
                        borderRadius: 2,
                        borderColor: 'primary.main',
                        color: 'primary.main',
                        '&:hover': {
                          borderColor: 'primary.dark',
                          backgroundColor: 'primary.50',
                        },
                      }}
                    >
                      Already have account?
                    </Button>
                  </Grid>
                </Grid>
              </Box>
            </Paper>
          </Grid>
        </Grid>
      </Container>
    </Box>
  );
};

export default StudentRegister;