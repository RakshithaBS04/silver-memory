import React, { useState } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  TextField,
  Chip,
  Box,
  Typography,
  CircularProgress,
  Alert
} from '@mui/material';
import { toast } from 'react-toastify';
import api from '../../services/api';

interface BulkPaymentDialogProps {
  open: boolean;
  onClose: () => void;
  selectedStudents: any[];
  onSuccess: () => void;
}

const BulkPaymentDialog: React.FC<BulkPaymentDialogProps> = ({
  open,
  onClose,
  selectedStudents,
  onSuccess
}) => {
  const [feeType, setFeeType] = useState('');
  const [paymentFrequency, setPaymentFrequency] = useState('');
  const [paymentMethod, setPaymentMethod] = useState('');
  const [paymentMonth, setPaymentMonth] = useState('');
  const [paymentYear, setPaymentYear] = useState(new Date().getFullYear().toString());
  const [notes, setNotes] = useState('');
  const [processing, setProcessing] = useState(false);

  const handleSubmit = async () => {
    if (!feeType || !paymentFrequency || !paymentMethod) {
      toast.error('Please fill all required fields');
      return;
    }

    setProcessing(true);
    try {
      const formData = new FormData();
      formData.append('studentIds', selectedStudents.map(s => s.id).join(','));
      formData.append('feeType', feeType);
      formData.append('paymentFrequency', paymentFrequency);
      formData.append('paymentMethod', paymentMethod);
      if (paymentMonth) formData.append('paymentMonth', paymentMonth);
      if (paymentYear) formData.append('paymentYear', paymentYear);
      if (notes) formData.append('notes', notes);

      const response = await api.post('/Payment/bulk-payment', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      });

      if (response.data?.success) {
        const result = response.data.data;
        toast.success(`Bulk payment completed! ${result.successfulPayments}/${result.totalStudents} payments processed successfully`);
        onSuccess();
        onClose();
      } else {
        toast.error(response.data?.message || 'Bulk payment failed');
      }
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Bulk payment failed');
    }
    setProcessing(false);
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
      <DialogTitle>Bulk Payment Processing</DialogTitle>
      <DialogContent>
        <Box sx={{ mb: 2 }}>
          <Typography variant="h6" gutterBottom>Selected Students ({selectedStudents.length})</Typography>
          <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1 }}>
            {selectedStudents.slice(0, 10).map((student) => (
              <Chip key={student.id} label={`${student.firstName} ${student.lastName}`} size="small" />
            ))}
            {selectedStudents.length > 10 && (
              <Chip label={`+${selectedStudents.length - 10} more`} size="small" variant="outlined" />
            )}
          </Box>
        </Box>

        <FormControl fullWidth sx={{ mb: 2 }}>
          <InputLabel>Fee Type *</InputLabel>
          <Select value={feeType} onChange={(e) => setFeeType(e.target.value)} label="Fee Type *">
            <MenuItem value="Tuition Fee">Tuition Fee</MenuItem>
            <MenuItem value="Library Fee">Library Fee</MenuItem>
            <MenuItem value="Bus Fee">Bus Fee</MenuItem>
          </Select>
        </FormControl>

        <FormControl fullWidth sx={{ mb: 2 }}>
          <InputLabel>Payment Frequency *</InputLabel>
          <Select value={paymentFrequency} onChange={(e) => setPaymentFrequency(e.target.value)} label="Payment Frequency *">
            <MenuItem value="Monthly">Monthly</MenuItem>
            <MenuItem value="Yearly">Yearly</MenuItem>
          </Select>
        </FormControl>

        <FormControl fullWidth sx={{ mb: 2 }}>
          <InputLabel>Payment Method *</InputLabel>
          <Select value={paymentMethod} onChange={(e) => setPaymentMethod(e.target.value)} label="Payment Method *">
            <MenuItem value="Cash">Cash</MenuItem>
            <MenuItem value="Cheque">Cheque</MenuItem>
          </Select>
        </FormControl>

        {paymentFrequency === 'Monthly' && (
          <Box sx={{ display: 'flex', gap: 2, mb: 2 }}>
            <FormControl sx={{ flex: 1 }}>
              <InputLabel>Month</InputLabel>
              <Select value={paymentMonth} onChange={(e) => setPaymentMonth(e.target.value)} label="Month">
                {Array.from({ length: 12 }, (_, i) => (
                  <MenuItem key={i + 1} value={i + 1}>
                    {new Date(0, i).toLocaleString('default', { month: 'long' })}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
            <TextField
              sx={{ flex: 1 }}
              label="Year"
              type="number"
              value={paymentYear}
              onChange={(e) => setPaymentYear(e.target.value)}
            />
          </Box>
        )}

        <TextField
          fullWidth
          label="Notes"
          multiline
          rows={3}
          value={notes}
          onChange={(e) => setNotes(e.target.value)}
          sx={{ mb: 2 }}
        />

        <Alert severity="info">
          This will process payments for all selected students with the same fee type and amount based on their class fee structure.
        </Alert>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose} disabled={processing}>Cancel</Button>
        <Button 
          variant="contained" 
          onClick={handleSubmit} 
          disabled={processing}
          startIcon={processing ? <CircularProgress size={20} /> : null}
        >
          {processing ? 'Processing...' : `Process ${selectedStudents.length} Payments`}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default BulkPaymentDialog;