import React, { useState, useEffect } from 'react';
import {
  Box,
  Card,
  CardContent,
  Typography,
  Grid,
  Chip,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Divider,
} from '@mui/material';
import {
  School,
  Payment,
  CalendarMonth,
  Discount,
} from '@mui/icons-material';
import api from '../services/api';

interface FeeStructure {
  id: number;
  classSectionId: number;
  class: number;
  section: string;
  tuitionFee: number;
  libraryFee: number;
  monthlyTuitionFee: number;
  monthlyLibraryFee: number;
  fullPaymentTuitionFee: number;
  fullPaymentLibraryFee: number;
  fullPaymentTotal: number;
  totalAnnualFee: number;
  monthlyTotal: number;
  busFeeUnder5Km: number;
  busFee5To10Km: number;
  busFee10To20Km: number;
  busFeeAbove20Km: number;
}

const FeeStructure: React.FC = () => {
  const [feeStructures, setFeeStructures] = useState<FeeStructure[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchFeeStructures();
  }, []);

  const fetchFeeStructures = async () => {
    try {
      const response = await api.get('/FeeStructure');
      if (response.data.success) {
        setFeeStructures(response.data.data);
      }
    } catch (error) {
      console.error('Error fetching fee structures:', error);
      setFeeStructures([]);
    } finally {
      setLoading(false);
    }
  };

  const formatCurrency = (amount: number) => {
    return new Intl.NumberFormat('en-IN', {
      style: 'currency',
      currency: 'INR',
      minimumFractionDigits: 0,
    }).format(amount);
  };

  // Group fees by unique fee amounts (same fees for multiple classes)
  const groupedByFees = feeStructures.reduce((acc, fee) => {
    const key = `${fee.tuitionFee}-${fee.libraryFee}`;
    if (!acc[key]) {
      acc[key] = {
        tuitionFee: fee.tuitionFee,
        libraryFee: fee.libraryFee,
        classes: []
      };
    }
    acc[key].classes.push(fee.class);
    return acc;
  }, {} as Record<string, { tuitionFee: number; libraryFee: number; classes: number[] }>);

  const feeGroups = Object.values(groupedByFees).map(group => ({
    ...group,
    classes: [...new Set(group.classes)].sort((a, b) => a - b)
  }));

  return (
    <Box className="animate-fade-in">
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
            Fee Structure
          </Typography>
          <Typography variant="h6" sx={{ opacity: 0.9 }}>
            Academic year fee structure with monthly and full payment options
          </Typography>
        </Box>
      </Box>

      {/* Summary Cards */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <School color="primary" />
                <Box>
                  <Typography variant="h6" fontWeight="bold">
                    {feeGroups.length}
                  </Typography>
                  <Typography color="textSecondary">Fee Groups</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <Payment color="success" />
                <Box>
                  <Typography variant="h6" fontWeight="bold">
                    Monthly
                  </Typography>
                  <Typography color="textSecondary">Payment Option</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <Discount color="error" />
                <Box>
                  <Typography variant="h6" fontWeight="bold">
                    5%
                  </Typography>
                  <Typography color="textSecondary">Full Payment Discount</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <CalendarMonth color="info" />
                <Box>
                  <Typography variant="h6" fontWeight="bold">
                    10
                  </Typography>
                  <Typography color="textSecondary">Months</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {/* Fee Structure by Groups */}
      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography variant="h5" fontWeight="bold" color="primary.main" mb={3}>
            Fee Structure by Class Groups
          </Typography>
          
          <Grid container spacing={3}>
            {feeGroups.map((group, index) => {
              const classRange = group.classes.length > 1 
                ? `${Math.min(...group.classes)}-${Math.max(...group.classes)}`
                : group.classes[0].toString();
              
              return (
                <Grid item xs={12} md={6} key={index}>
                  <Card variant="outlined">
                    <CardContent>
                      <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
                        <Typography variant="h6" fontWeight="bold">
                          Class {classRange}
                        </Typography>
                        <Chip label={`Class ${classRange}`} size="small" />
                      </Box>

                        {/* Annual Fees */}
                        <Typography variant="subtitle2" color="primary" fontWeight="bold" mb={1}>
                          Annual Fees
                        </Typography>
                        <Box mb={2}>
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">Tuition Fee:</Typography>
                            <Typography variant="body2" fontWeight="bold">
                              {formatCurrency(group.tuitionFee)}
                            </Typography>
                          </Box>
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">Library Fee:</Typography>
                            <Typography variant="body2" fontWeight="bold">
                              {formatCurrency(group.libraryFee)}
                            </Typography>
                          </Box>
                          <Divider sx={{ my: 1 }} />
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2" fontWeight="bold">Total Annual:</Typography>
                            <Typography variant="body2" fontWeight="bold" color="primary">
                              {formatCurrency(group.tuitionFee + group.libraryFee)}
                            </Typography>
                          </Box>
                        </Box>

                        {/* Monthly Payment */}
                        <Typography variant="subtitle2" color="success.main" fontWeight="bold" mb={1}>
                          Monthly Payment
                        </Typography>
                        <Box mb={2}>
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">Monthly Tuition:</Typography>
                            <Typography variant="body2" fontWeight="bold">
                              {formatCurrency(group.tuitionFee / 10)}
                            </Typography>
                          </Box>
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">Monthly Library:</Typography>
                            <Typography variant="body2" fontWeight="bold">
                              {formatCurrency(group.libraryFee / 10)}
                            </Typography>
                          </Box>
                          <Divider sx={{ my: 1 }} />
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2" fontWeight="bold">Monthly Total:</Typography>
                            <Typography variant="body2" fontWeight="bold" color="success.main">
                              {formatCurrency((group.tuitionFee + group.libraryFee) / 10)}
                            </Typography>
                          </Box>
                        </Box>

                        {/* Full Payment with Discount */}
                        <Typography variant="subtitle2" color="error.main" fontWeight="bold" mb={1}>
                          Full Payment (5% Discount)
                        </Typography>
                        <Box>
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">Discounted Tuition:</Typography>
                            <Typography variant="body2" fontWeight="bold">
                              {formatCurrency(group.tuitionFee * 0.95)}
                            </Typography>
                          </Box>
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2">Discounted Library:</Typography>
                            <Typography variant="body2" fontWeight="bold">
                              {formatCurrency(group.libraryFee * 0.95)}
                            </Typography>
                          </Box>
                          <Divider sx={{ my: 1 }} />
                          <Box display="flex" justifyContent="space-between">
                            <Typography variant="body2" fontWeight="bold">Full Payment Total:</Typography>
                            <Typography variant="body2" fontWeight="bold" color="error.main">
                              {formatCurrency((group.tuitionFee + group.libraryFee) * 0.95)}
                            </Typography>
                          </Box>
                          <Typography variant="caption" color="success.main">
                            You save: {formatCurrency((group.tuitionFee + group.libraryFee) * 0.05)}
                          </Typography>
                        </Box>
                    </CardContent>
                  </Card>
                </Grid>
              );
            })}
          </Grid>
        </CardContent>
      </Card>

      {/* Bus Fee Structure */}
      <Card>
        <CardContent>
          <Typography variant="h5" fontWeight="bold" color="primary.main" mb={3}>
            Bus Fee Structure (Annual)
          </Typography>
          <TableContainer component={Paper} variant="outlined">
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell><strong>Distance Range</strong></TableCell>
                  <TableCell align="right"><strong>Annual Fee</strong></TableCell>
                  <TableCell align="right"><strong>Monthly Fee</strong></TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                <TableRow>
                  <TableCell>Under 5 km</TableCell>
                  <TableCell align="right">{formatCurrency(8000)}</TableCell>
                  <TableCell align="right">{formatCurrency(8000 / 12)}</TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>5-10 km</TableCell>
                  <TableCell align="right">{formatCurrency(15000)}</TableCell>
                  <TableCell align="right">{formatCurrency(15000 / 12)}</TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>10-20 km</TableCell>
                  <TableCell align="right">{formatCurrency(20000)}</TableCell>
                  <TableCell align="right">{formatCurrency(20000 / 12)}</TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>Above 20 km</TableCell>
                  <TableCell align="right">{formatCurrency(30000)}</TableCell>
                  <TableCell align="right">{formatCurrency(30000 / 12)}</TableCell>
                </TableRow>
              </TableBody>
            </Table>
          </TableContainer>
        </CardContent>
      </Card>
    </Box>
  );
};

export default FeeStructure;