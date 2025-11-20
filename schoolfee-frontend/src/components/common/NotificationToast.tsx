import React from 'react';
import { Snackbar, Alert, AlertTitle } from '@mui/material';

interface NotificationToastProps {
  open: boolean;
  onClose: () => void;
  severity: 'success' | 'info' | 'warning' | 'error';
  title: string;
  message: string;
}

const NotificationToast: React.FC<NotificationToastProps> = ({
  open,
  onClose,
  severity,
  title,
  message,
}) => {
  return (
    <Snackbar
      open={open}
      autoHideDuration={6000}
      onClose={onClose}
      anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
    >
      <Alert onClose={onClose} severity={severity} sx={{ width: '100%' }}>
        <AlertTitle>{title}</AlertTitle>
        {message}
      </Alert>
    </Snackbar>
  );
};

export default NotificationToast;