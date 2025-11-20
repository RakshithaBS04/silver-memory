import React, { useState } from 'react';
import {Box,Card,CardContent,TextField,Button,Typography,Alert,Container,Avatar,Link,Grid,Paper,MenuItem,FormControl,InputLabel,Select,Divider,useTheme,useMediaQuery,IconButton,} from '@mui/material';
import { PersonAdd, School, Email,Phone,Person,Visibility,VisibilityOff,GroupAddOutlined,SecurityOutlined,VerifiedUserOutlined,AdminPanelSettingsOutlined} from '@mui/icons-material';
import { toast } from 'react-toastify';
import Swal from 'sweetalert2';
import { authService } from '../../services/authService';
import { useNavigate } from 'react-router-dom';

const Register: React.FC = () => {
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    confirmPassword: '',
    phoneNumber: '',
    role: '',
    studentId: '',
    usesBusService: false,
    distanceFromSchool: 0,
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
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
    if (!emailRegex.test(formData.email)) newErrors.email = 'Please enter a valid email address';
    
    const phoneRegex = /^[0-9]{10}$/;
    if (!phoneRegex.test(formData.phoneNumber)) newErrors.phoneNumber = 'Phone number must be 10 digits';
    
    if (formData.password.length < 6) newErrors.password = 'Password must be at least 6 characters';
    if (formData.password !== formData.confirmPassword) newErrors.confirmPassword = 'Passwords do not match';
    
    if (!formData.role) newErrors.role = 'Please select a role';
    
    if (formData.role === 'Parent' && !formData.studentId.trim()) {
      newErrors.studentId = 'Student ID is required for parent registration';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    setSuccess('');

    if (!validateForm()) {
      toast.error('Please fix the validation errors');
      setLoading(false);
      return;
    }

    try {
      const response = await authService.register({
        firstName: formData.firstName,
        lastName: formData.lastName,
        email: formData.email,
        password: formData.password,
        phoneNumber: formData.phoneNumber,
        role: formData.role,
        studentId: formData.studentId,
        usesBusService: formData.usesBusService,
        distanceFromSchool: formData.distanceFromSchool,
      });

      if (response.success) {
        await Swal.fire({
          title: 'Registration Successful!',
          html: `
            <div style="text-align: center;">
              <p>Your account has been created successfully.</p>
              <p><strong>Please wait for admin approval.</strong></p>
              <p>You will be redirected to login page.</p>
            </div>
          `,
          icon: 'success',
          confirmButtonColor: '#10b981',
          background: '#ffffff',
          borderRadius: '16px',
          timer: 4000,
          timerProgressBar: true,
          customClass: {
            popup: 'swal-custom-popup'
          }
        });
        navigate('/login');
      } else {
        toast.error(response.message || 'Registration failed');
        setError(response.message || 'Registration failed');
      }
    } catch (err: any) {
      let errorMessage = 'Registration failed';
      
      // Handle specific error cases
      if (err.message?.includes('rate limit') || err.response?.status === 429) {
        errorMessage = 'Too many registration attempts. Please try again later.';
      } else if (err.response?.data?.message) {
        errorMessage = err.response.data.message;
      } else if (err.message) {
        errorMessage = err.message;
      }
      
      toast.error(errorMessage);
      setError(errorMessage);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        background: {
          xs: 'linear-gradient(135deg, #f59e0b 0%, #ef4444 50%, #ec4899 100%)',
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
                background: 'linear-gradient(135deg, #f59e0b 0%, #ef4444 50%, #ec4899 100%)',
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
                  left: '-50%',
                  width: '200%',
                  height: '200%',
                  background: 'radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%)',
                  animation: 'float 8s ease-in-out infinite',
                },
                '@keyframes float': {
                  '0%, 100%': { transform: 'translateX(0px) rotate(0deg)' },
                  '50%': { transform: 'translateX(-10px) rotate(180deg)' },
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
                  <GroupAddOutlined sx={{ fontSize: { xs: 60, md: 80 } }} />
                </Box>
                <Typography 
                  variant={isMobile ? 'h4' : 'h2'} 
                  component="h1" 
                  gutterBottom 
                  fontWeight="bold"
                  sx={{ mb: 2 }}
                >
                  Join FeeMaster 360
                </Typography>
                <Typography 
                  variant={isMobile ? 'body1' : 'h6'} 
                  textAlign="center" 
                  sx={{ opacity: 0.95, mb: 3, fontWeight: 500 }}
                >
                  Create your account to get started
                </Typography>
                
                {/* Role highlights */}
                <Box sx={{ mt: 4, display: { xs: 'none', md: 'block' } }}>
                  <Grid container spacing={3}>
                    <Grid item xs={12}>
                      <Box sx={{ textAlign: 'center', mb: 2 }}>
                        <AdminPanelSettingsOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Staff & Admin Access
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <SecurityOutlined sx={{ fontSize: 35, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8, fontSize: '0.8rem' }}>
                          Secure Registration
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <VerifiedUserOutlined sx={{ fontSize: 35, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8, fontSize: '0.8rem' }}>
                          Admin Approval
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
                    bgcolor: 'secondary.main',
                    width: 56,
                    height: 56,
                    boxShadow: '0 8px 32px rgba(245, 158, 11, 0.3)',
                  }}
                >
                  <PersonAdd sx={{ fontSize: 28 }} />
                </Avatar>
                <Typography component="h1" variant="h4" fontWeight="bold" sx={{ mt: 2 }}>
                  Create Account
                </Typography>
                <Typography variant="body1" color="text.secondary" sx={{ mt: 1, textAlign: 'center' }}>
                  Join our school fee management system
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
                  <Grid item xs={12}>
                    <TextField
                      required
                      fullWidth
                      name="email"
                      label="Email Address"
                      type="email"
                      value={formData.email}
                      onChange={handleChange}
                      error={!!errors.email}
                      helperText={errors.email}
                      InputProps={{
                        startAdornment: (
                          <Email sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12}>
                    <TextField
                      required
                      fullWidth
                      name="phoneNumber"
                      label="Phone Number"
                      value={formData.phoneNumber}
                      onChange={handleChange}
                      error={!!errors.phoneNumber}
                      helperText={errors.phoneNumber}
                      InputProps={{
                        startAdornment: (
                          <Phone sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12}>
                    <FormControl fullWidth required error={!!errors.role}>
                      <InputLabel>Role</InputLabel>
                      <Select
                        name="role"
                        value={formData.role}
                        label="Role"
                        onChange={(e) => setFormData({ ...formData, role: e.target.value })}
                      >
                        <MenuItem value="Parent">Parent</MenuItem>
                        <MenuItem value="Staff">Staff</MenuItem>
                      </Select>
                    </FormControl>
                  </Grid>
                  {formData.role === 'Parent' && (
                    <>
                      <Grid item xs={12}>
                        <TextField
                          required
                          fullWidth
                          name="studentId"
                          label="Student ID"
                          value={formData.studentId}
                          onChange={handleChange}
                          error={!!errors.studentId}
                          helperText={errors.studentId || 'Enter the Student ID received after student approval'}
                          placeholder="e.g., STU01A001"
                        />
                      </Grid>
                      <Grid item xs={12}>
                        <FormControl fullWidth>
                          <InputLabel>Bus Service Required?</InputLabel>
                          <Select
                            name="usesBusService"
                            value={formData.usesBusService ? 'yes' : 'no'}
                            label="Bus Service Required?"
                            onChange={(e) => {
                              const useBus = e.target.value === 'yes';
                              setFormData({ 
                                ...formData, 
                                usesBusService: useBus,
                                distanceFromSchool: useBus ? formData.distanceFromSchool : 0
                              });
                            }}
                          >
                            <MenuItem value="no">No</MenuItem>
                            <MenuItem value="yes">Yes</MenuItem>
                          </Select>
                        </FormControl>
                      </Grid>
                      {formData.usesBusService && (
                        <Grid item xs={12}>
                          <TextField
                            required
                            fullWidth
                            name="distanceFromSchool"
                            label="Distance from School (km)"
                            type="number"
                            value={formData.distanceFromSchool}
                            onChange={(e) => setFormData({ ...formData, distanceFromSchool: parseFloat(e.target.value) || 0 })}
                            inputProps={{ min: 0, step: 0.1 }}
                            helperText="Enter the distance from your home to school in kilometers"
                          />
                        </Grid>
                      )}
                    </>
                  )}
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="password"
                      label="Password"
                      type={showPassword ? 'text' : 'password'}
                      value={formData.password}
                      onChange={handleChange}
                      error={!!errors.password}
                      helperText={errors.password}
                      InputProps={{
                        endAdornment: (
                          <IconButton
                            onClick={() => setShowPassword(!showPassword)}
                            edge="end"
                            sx={{ color: 'text.secondary' }}
                          >
                            {showPassword ? <VisibilityOff /> : <Visibility />}
                          </IconButton>
                        ),
                      }}
                    />
                  </Grid>
                  <Grid item xs={12} sm={6}>
                    <TextField
                      required
                      fullWidth
                      name="confirmPassword"
                      label="Confirm Password"
                      type={showConfirmPassword ? 'text' : 'password'}
                      value={formData.confirmPassword}
                      onChange={handleChange}
                      error={!!errors.confirmPassword}
                      helperText={errors.confirmPassword}
                      InputProps={{
                        endAdornment: (
                          <IconButton
                            onClick={() => setShowConfirmPassword(!showConfirmPassword)}
                            edge="end"
                            sx={{ color: 'text.secondary' }}
                          >
                            {showConfirmPassword ? <VisibilityOff /> : <Visibility />}
                          </IconButton>
                        ),
                      }}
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
                    background: 'linear-gradient(135deg, #f59e0b 0%, #ef4444 100%)',
                    boxShadow: '0 8px 32px rgba(245, 158, 11, 0.3)',
                    '&:hover': {
                      background: 'linear-gradient(135deg, #d97706 0%, #dc2626 100%)',
                      boxShadow: '0 12px 40px rgba(245, 158, 11, 0.4)',
                    },
                    '&:disabled': {
                      background: 'rgba(0, 0, 0, 0.12)',
                    },
                  }}
                >
                  {loading ? 'Creating Account...' : 'Create Account'}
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
                      href="/student-register"
                      sx={{
                        py: 1.2,
                        borderRadius: 2,
                        borderColor: 'success.main',
                        color: 'success.main',
                        '&:hover': {
                          borderColor: 'success.dark',
                          backgroundColor: 'success.50',
                        },
                      }}
                    >
                      Student Registration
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

export default Register;