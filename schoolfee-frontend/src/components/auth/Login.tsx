import React, { useState } from 'react';
import {Box,Card,CardContent,TextField,Button,Typography,Alert,Container,Avatar,Link,Grid,Paper,Divider,useTheme,useMediaQuery,} from '@mui/material';
import { toast } from 'react-toastify';
import Swal from 'sweetalert2';
import { LockOutlined, School, Visibility, VisibilityOff, Email,SecurityOutlined,GradientOutlined,AutoStoriesOutlined,PeopleOutlined,PaymentOutlined} from '@mui/icons-material';
import { useAuth } from '../../context/AuthContext';
import { useNavigate } from 'react-router-dom';

const Login: React.FC = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [showPassword, setShowPassword] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {};

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) newErrors.email = 'Please enter a valid email address';
    
    if (password.length < 6) newErrors.password = 'Password must be at least 6 characters';

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');

    if (!validateForm()) {
      toast.error('Please fix the validation errors');
      setLoading(false);
      return;
    }

    try {
      await login(email, password);
      toast.success('Welcome back! Login successful!');
      navigate('/dashboard');
    } catch (err: any) {
      let errorMessage = 'Invalid credentials. Please try again.';
      
      // Handle specific error cases
      if (err.message?.includes('rate limit') || err.message?.includes('Too many')) {
        errorMessage = 'Too many login attempts. Please wait before trying again.';
      } else if (err.response?.status === 429) {
        errorMessage = 'Rate limit exceeded. Please try again in a few minutes.';
      } else if (err.message) {
        errorMessage = err.message;
      }
      
      await Swal.fire({
        title: 'Login Failed',
        text: errorMessage,
        icon: 'error',
        confirmButtonColor: '#ef4444',
        background: '#ffffff',
        borderRadius: '16px',
        customClass: {
          popup: 'swal-custom-popup'
        }
      });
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
          xs: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 50%, #06b6d4 100%)',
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
        <Grid container spacing={0} sx={{ minHeight: { xs: 'auto', md: '85vh' } }}>
          {/* Left Panel - Brand & Features */}
          <Grid item xs={12} md={6}>
            <Paper
              elevation={0}
              sx={{
                height: { xs: 'auto', md: '100%' },
                background: 'linear-gradient(135deg, rgba(30, 58, 138, 0.7) 0%, rgba(59, 130, 246, 0.6) 50%, rgba(6, 182, 212, 0.7) 100%), url("/loginpage.jpg")',
                backgroundSize: 'cover',
                backgroundPosition: 'center',
                backgroundRepeat: 'no-repeat',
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
                  top: 0,
                  left: 0,
                  right: 0,
                  bottom: 0,
                  background: 'rgba(30, 58, 138, 0.3)',
                  zIndex: 1,
                },
                '&::after': {
                  content: '""',
                  position: 'absolute',
                  top: '-50%',
                  right: '-50%',
                  width: '200%',
                  height: '200%',
                  background: 'radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%)',
                  animation: 'float 6s ease-in-out infinite',
                  zIndex: 1,
                },
                '@keyframes float': {
                  '0%, 100%': { transform: 'translateY(0px) rotate(0deg)' },
                  '50%': { transform: 'translateY(-20px) rotate(180deg)' },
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
                  <School sx={{ fontSize: { xs: 60, md: 80 } }} />
                </Box>
                <Typography 
                  variant={isMobile ? 'h4' : 'h2'} 
                  component="h1" 
                  gutterBottom 
                  fontWeight="bold"
                  sx={{ mb: 2 }}
                >
                  FeeMaster 360
                </Typography>
                <Typography 
                  variant={isMobile ? 'body1' : 'h6'} 
                  textAlign="center" 
                  sx={{ opacity: 0.95, mb: 3, fontWeight: 500 }}
                >
                  Complete School Fee Management Solution
                </Typography>
                
                {/* Feature highlights */}
                <Box sx={{ mt: 4, display: { xs: 'none', md: 'block' } }}>
                  <Grid container spacing={3}>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <PaymentOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Easy Payments
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <PeopleOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Student Management
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <AutoStoriesOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Academic Records
                        </Typography>
                      </Box>
                    </Grid>
                    <Grid item xs={6}>
                      <Box sx={{ textAlign: 'center' }}>
                        <SecurityOutlined sx={{ fontSize: 40, mb: 1, opacity: 0.9 }} />
                        <Typography variant="body2" sx={{ opacity: 0.8 }}>
                          Secure & Reliable
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>
                </Box>
              </Box>
            </Paper>
          </Grid>
          
          {/* Right Panel - Login Form */}
          <Grid item xs={12} md={6}>
            <Paper
              elevation={0}
              sx={{
                height: { xs: 'auto', md: '100%' },
                display: 'flex',
                flexDirection: 'column',
                justifyContent: 'center',
                p: { xs: 3, sm: 4, md: 5 },
                borderRadius: { xs: '0 0 20px 20px', md: '0 20px 20px 0' },
                background: 'rgba(255, 255, 255, 0.98)',
                backdropFilter: 'blur(20px)',
              }}
            >
              <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', mb: 4 }}>
                <Avatar 
                  sx={{ 
                    m: 1, 
                    bgcolor: 'primary.main',
                    width: 56,
                    height: 56,
                    boxShadow: '0 8px 32px rgba(30, 58, 138, 0.3)',
                  }}
                >
                  <LockOutlined sx={{ fontSize: 28 }} />
                </Avatar>
                <Typography component="h1" variant="h4" fontWeight="bold" sx={{ mt: 2 }}>
                  Welcome Back
                </Typography>
                <Typography variant="body1" color="text.secondary" sx={{ mt: 1, textAlign: 'center' }}>
                  Sign in to access your school management dashboard
                </Typography>
              </Box>

              {error && (
                <Alert 
                  severity="error" 
                  sx={{ 
                    mb: 3,
                    borderRadius: 2,
                    '& .MuiAlert-icon': {
                      fontSize: '1.2rem',
                    },
                  }}
                >
                  {error}
                </Alert>
              )}

              <Box component="form" onSubmit={handleSubmit} sx={{ mt: 1 }}>
                <TextField
                  margin="normal"
                  required
                  fullWidth
                  id="email"
                  label="Email Address"
                  name="email"
                  autoComplete="email"
                  autoFocus
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  error={!!errors.email}
                  helperText={errors.email}
                  sx={{ 
                    mb: 2,
                    '& .MuiOutlinedInput-root': {
                      '& fieldset': {
                        borderColor: 'rgba(0, 0, 0, 0.12)',
                      },
                    },
                  }}
                  InputProps={{
                    startAdornment: (
                      <Email sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                    ),
                  }}
                />
                <TextField
                  margin="normal"
                  required
                  fullWidth
                  name="password"
                  label="Password"
                  type={showPassword ? 'text' : 'password'}
                  id="password"
                  autoComplete="current-password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  error={!!errors.password}
                  helperText={errors.password}
                  sx={{ 
                    mb: 3,
                    '& .MuiOutlinedInput-root': {
                      '& fieldset': {
                        borderColor: 'rgba(0, 0, 0, 0.12)',
                      },
                    },
                  }}
                  InputProps={{
                    startAdornment: (
                      <LockOutlined sx={{ color: 'text.secondary', mr: 1, ml: 1 }} />
                    ),
                    endAdornment: (
                      <Button
                        onClick={() => setShowPassword(!showPassword)}
                        sx={{ minWidth: 'auto', p: 1, color: 'text.secondary' }}
                      >
                        {showPassword ? <VisibilityOff /> : <Visibility />}
                      </Button>
                    ),
                  }}
                />
                
                <Button
                  type="submit"
                  fullWidth
                  variant="contained"
                  disabled={loading}
                  sx={{
                    mt: 2,
                    mb: 3,
                    py: 1.8,
                    fontSize: '1.1rem',
                    fontWeight: 'bold',
                    borderRadius: 3,
                    background: 'linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%)',
                    boxShadow: '0 8px 32px rgba(30, 58, 138, 0.3)',
                    '&:hover': {
                      background: 'linear-gradient(135deg, #1e40af 0%, #2563eb 100%)',
                      boxShadow: '0 12px 40px rgba(30, 58, 138, 0.4)',
                    },
                    '&:disabled': {
                      background: 'rgba(0, 0, 0, 0.12)',
                    },
                  }}
                >
                  {loading ? 'Signing In...' : 'Sign In'}
                </Button>
                
                <Divider sx={{ my: 2 }}>
                  <Typography variant="body2" color="text.secondary">
                    New to FeeMaster 360?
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
                        borderColor: 'primary.main',
                        color: 'primary.main',
                        '&:hover': {
                          borderColor: 'primary.dark',
                          backgroundColor: 'primary.50',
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
                      Staff/Parent Sign Up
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

export default Login;