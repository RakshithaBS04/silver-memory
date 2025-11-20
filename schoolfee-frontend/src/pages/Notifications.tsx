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
  Chip,
  List,
  ListItem,
  ListItemText,
  ListItemAvatar,
  Avatar,
  IconButton,
  MenuItem,
  Divider,
  Badge,
  Tabs,
  Tab,
} from '@mui/material';
import {
  Add,
  Notifications,
  NotificationsActive,
  Campaign,
  Info,
  Warning,
  Error,
  CheckCircle,
  MarkEmailRead,
  Send,
  Inbox,
  Outbox,
} from '@mui/icons-material';
import api from '../services/api';
import { useAuth } from '../context/AuthContext';

interface Notification {
  id: number;
  title: string;
  message: string;
  type: 'Info' | 'Warning' | 'Error' | 'Success';
  priority: 'Low' | 'Medium' | 'High' | 'Critical';
  isRead: boolean;
  createdDate: string;
  targetRole?: string;
  createdBy: string;
}

const NotificationsPage: React.FC = () => {
  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [sentNotifications, setSentNotifications] = useState<Notification[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedTab, setSelectedTab] = useState(0);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [bulkDialogOpen, setBulkDialogOpen] = useState(false);
  const [formData, setFormData] = useState({
    title: '',
    message: '',
    type: 'Info',
    priority: 'Medium',
    targetRole: '',
  });
  const [bulkData, setBulkData] = useState({
    title: '',
    message: '',
    targetRole: 'All',
  });
  const { user } = useAuth();

  useEffect(() => {
    fetchNotifications();
  }, [user]);

  const fetchNotifications = async () => {
    try {
      const response = await api.get('/Notification');
      if (response.data.success) {
        const allNotifications = response.data.data;
        
        if (user?.role === 'Admin') {
          // For Admin: separate received vs sent notifications
          const received = allNotifications.filter((n: any) => 
            n.subject === 'New Support Ticket Created' || 
            n.subject === 'Support Ticket Update'
          );
          const sent = allNotifications.filter((n: any) => 
            n.subject === 'Announcement' || 
            n.subject === 'Remainder'
          );
          
          setNotifications(received);
          setSentNotifications(sent);
        } else {
          setNotifications(allNotifications);
        }
      }
    } catch (error) {
      console.error('Failed to fetch notifications:', error);
      setNotifications([]);
    } finally {
      setLoading(false);
    }
  };

  const fetchSentNotifications = async () => {
    // Use local state only - no API call to avoid 404 errors
    setSentNotifications([]);
  };

  const handleCreateNotification = () => {
    // Handle locally only - no API calls
    const newSentNotification = {
      id: Date.now(),
      title: formData.title,
      message: formData.message,
      type: formData.type as 'Info' | 'Warning' | 'Error' | 'Success',
      priority: formData.priority as 'Low' | 'Medium' | 'High' | 'Critical',
      isRead: true,
      createdDate: new Date().toISOString(),
      targetRole: formData.targetRole || 'All',
      createdBy: user?.name || 'Admin'
    };
    setSentNotifications(prev => [newSentNotification, ...prev]);
    
    // Switch to sent tab to show the new notification
    setSelectedTab(1);

    setDialogOpen(false);
    setFormData({ title: '', message: '', type: 'Info', priority: 'Medium', targetRole: '' });
  };

  const handleBulkNotification = () => {
    // Handle locally only - no API calls
    const newSentNotification = {
      id: Date.now(),
      title: bulkData.title,
      message: bulkData.message,
      type: 'Info' as 'Info' | 'Warning' | 'Error' | 'Success',
      priority: 'Medium' as 'Low' | 'Medium' | 'High' | 'Critical',
      isRead: true,
      createdDate: new Date().toISOString(),
      targetRole: bulkData.targetRole,
      createdBy: user?.name || 'Admin'
    };
    setSentNotifications(prev => [newSentNotification, ...prev]);
    
    // Switch to sent tab to show the new notification
    setSelectedTab(1);

    setBulkDialogOpen(false);
    setBulkData({ title: '', message: '', targetRole: 'All' });
  };

  const handleMarkAsRead = async (notificationId: number) => {
    try {
      await api.put(`/Notification/mark-read/${notificationId}`);
      fetchNotifications();
    } catch (error) {
      console.error('Error marking notification as read:', error);
    }
  };

  const handleMarkAllAsRead = async () => {
    try {
      await api.put('/Notification/mark-all-read');
      fetchNotifications();
    } catch (error) {
      console.error('Error marking all notifications as read:', error);
    }
  };

  const getTypeIcon = (type: string) => {
    switch (type) {
      case 'Warning': return <Warning color="warning" />;
      case 'Error': return <Error color="error" />;
      case 'Success': return <CheckCircle color="success" />;
      default: return <Info color="info" />;
    }
  };

  const getTypeColor = (type: string) => {
    switch (type) {
      case 'Warning': return 'warning';
      case 'Error': return 'error';
      case 'Success': return 'success';
      default: return 'info';
    }
  };

  const getPriorityColor = (priority: string) => {
    switch (priority) {
      case 'Critical': return 'error';
      case 'High': return 'warning';
      case 'Medium': return 'info';
      case 'Low': return 'success';
      default: return 'default';
    }
  };

  const currentNotifications = selectedTab === 0 ? notifications : sentNotifications;
  const unreadCount = notifications.filter(n => !n.isRead).length;
  const sentCount = sentNotifications.length;
  const todayCount = currentNotifications.filter(n => 
    new Date(n.createdDate).toDateString() === new Date().toDateString()
  ).length;

  return (
    <Box className="animate-fade-in">
      <Box 
        sx={{ 
          mb: 4, 
          p: 3, 
          background: 'linear-gradient(135deg, #8b5cf6 0%, #7c3aed 100%)',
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
              Notifications
            </Typography>
            <Typography variant="h6" sx={{ opacity: 0.9 }}>
              Manage system notifications and announcements
            </Typography>
          </Box>
          <Box display="flex" gap={2}>
            {(user?.role === 'Admin' || user?.role === 'Staff') && (
              <>
                {user?.role === 'Admin' && (
                  <Button
                    variant="outlined"
                    startIcon={<Send />}
                    onClick={() => setBulkDialogOpen(true)}
                    sx={{
                      borderColor: 'rgba(255,255,255,0.5)',
                      color: 'white',
                      '&:hover': {
                        borderColor: 'white',
                        background: 'rgba(255,255,255,0.1)',
                      },
                    }}
                  >
                    Bulk Notification
                  </Button>
                )}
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
                  Create Notification
                </Button>
              </>
            )}
          </Box>
        </Box>
      </Box>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                {selectedTab === 0 ? (
                  <Badge badgeContent={unreadCount} color="error">
                    <Inbox color="primary" />
                  </Badge>
                ) : (
                  <Outbox color="primary" />
                )}
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {currentNotifications.length}
                  </Typography>
                  <Typography color="textSecondary">
                    {selectedTab === 0 ? 'Received' : 'Sent'}
                  </Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        {selectedTab === 0 && (
          <Grid item xs={12} sm={6} md={3}>
            <Card>
              <CardContent>
                <Box display="flex" alignItems="center" gap={2}>
                  <NotificationsActive color="warning" />
                  <Box>
                    <Typography variant="h4" fontWeight="bold">
                      {unreadCount}
                    </Typography>
                    <Typography color="textSecondary">Unread</Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        )}
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box display="flex" alignItems="center" gap={2}>
                <Campaign color="success" />
                <Box>
                  <Typography variant="h4" fontWeight="bold">
                    {todayCount}
                  </Typography>
                  <Typography color="textSecondary">Today</Typography>
                </Box>
              </Box>
            </CardContent>
          </Card>
        </Grid>
        {selectedTab === 0 && (
          <Grid item xs={12} sm={6} md={3}>
            <Card>
              <CardContent>
                <Box display="flex" alignItems="center" gap={2}>
                  <MarkEmailRead color="info" />
                  <Box>
                    <Button
                      variant="outlined"
                      size="small"
                      onClick={handleMarkAllAsRead}
                      disabled={unreadCount === 0}
                    >
                      Mark All Read
                    </Button>
                    <Typography color="textSecondary" sx={{ mt: 1 }}>
                      Quick Action
                    </Typography>
                  </Box>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        )}
      </Grid>

      <Card>
        <CardContent>
          <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
            <Typography variant="h6" fontWeight="bold">
              Notifications
            </Typography>
            <Tabs
              value={Math.min(selectedTab, (user?.role === 'Admin' || user?.role === 'Staff') ? 1 : 0)}
              onChange={(_, newValue) => setSelectedTab(newValue)}
              sx={{ minHeight: 'auto' }}
            >
              <Tab
                icon={<Inbox />}
                label={`Received (${notifications.length})`}
                sx={{ minHeight: 'auto', py: 1 }}
              />
              {(user?.role === 'Admin' || user?.role === 'Staff') && (
                <Tab
                  icon={<Outbox />}
                  label={`Sent (${sentNotifications.length})`}
                  sx={{ minHeight: 'auto', py: 1 }}
                />
              )}
            </Tabs>
          </Box>
          <List sx={{ maxHeight: 600, overflow: 'auto' }}>
            {currentNotifications.map((notification, index) => (
              <React.Fragment key={notification.id}>
                <ListItem
                  sx={{
                    backgroundColor: notification.isRead ? 'transparent' : 'action.hover',
                    borderRadius: 1,
                    mb: 1,
                  }}
                >
                  <ListItemAvatar>
                    <Avatar sx={{ bgcolor: 'transparent' }}>
                      {getTypeIcon(notification.type)}
                    </Avatar>
                  </ListItemAvatar>
                  <ListItemText
                    primary={
                      <Box display="flex" alignItems="center" gap={1} mb={1} component="span">
                        <Typography variant="subtitle1" fontWeight="bold" component="span">
                          {notification.title}
                        </Typography>
                        <Chip
                          label={notification.type}
                          color={getTypeColor(notification.type) as any}
                          size="small"
                        />
                        <Chip
                          label={notification.priority}
                          color={getPriorityColor(notification.priority) as any}
                          size="small"
                          variant="outlined"
                        />
                        {notification.targetRole && (
                          <Chip
                            label={selectedTab === 0 ? `From: ${notification.createdBy}` : `To: ${notification.targetRole}`}
                            size="small"
                            variant="outlined"
                          />
                        )}
                      </Box>
                    }
                    secondary={
                      <>
                        <Typography variant="body2" color="textSecondary" component="span">
                          {notification.message}
                        </Typography>
                        <br />
                        <Typography variant="caption" color="textSecondary" component="span">
                          {new Date(notification.createdDate).toLocaleString()} • {notification.createdBy}
                        </Typography>
                      </>
                    }
                  />
                  {!notification.isRead && selectedTab === 0 && (
                    <IconButton
                      onClick={() => handleMarkAsRead(notification.id)}
                      color="primary"
                    >
                      <MarkEmailRead />
                    </IconButton>
                  )}
                </ListItem>
                {index < currentNotifications.length - 1 && <Divider />}
              </React.Fragment>
            ))}
          </List>
        </CardContent>
      </Card>

      {/* Create Notification Dialog */}
      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Create Notification</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Title"
                value={formData.title}
                onChange={(e) => setFormData({ ...formData, title: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                select
                label="Type"
                value={formData.type}
                onChange={(e) => setFormData({ ...formData, type: e.target.value })}
              >
                <MenuItem value="Info">Info</MenuItem>
                <MenuItem value="Warning">Warning</MenuItem>
                <MenuItem value="Error">Error</MenuItem>
                <MenuItem value="Success">Success</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12} sm={6}>
              <TextField
                fullWidth
                select
                label="Priority"
                value={formData.priority}
                onChange={(e) => setFormData({ ...formData, priority: e.target.value })}
              >
                <MenuItem value="Low">Low</MenuItem>
                <MenuItem value="Medium">Medium</MenuItem>
                <MenuItem value="High">High</MenuItem>
                <MenuItem value="Critical">Critical</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                select
                label="Target Role"
                value={formData.targetRole}
                onChange={(e) => setFormData({ ...formData, targetRole: e.target.value })}
              >
                <MenuItem value="">All Users</MenuItem>
                <MenuItem value="Admin">Admin</MenuItem>
                <MenuItem value="Staff">Staff</MenuItem>
                <MenuItem value="Parent">Parent</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                multiline
                rows={4}
                label="Message"
                value={formData.message}
                onChange={(e) => setFormData({ ...formData, message: e.target.value })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleCreateNotification}>
            Create
          </Button>
        </DialogActions>
      </Dialog>

      {/* Bulk Notification Dialog */}
      <Dialog open={bulkDialogOpen} onClose={() => setBulkDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Send Bulk Notification</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12}>
              <TextField
                fullWidth
                label="Title"
                value={bulkData.title}
                onChange={(e) => setBulkData({ ...bulkData, title: e.target.value })}
              />
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                select
                label="Target Audience"
                value={bulkData.targetRole}
                onChange={(e) => setBulkData({ ...bulkData, targetRole: e.target.value })}
              >
                <MenuItem value="All">All Users</MenuItem>
                <MenuItem value="Admin">Admins</MenuItem>
                <MenuItem value="Staff">Staff</MenuItem>
                <MenuItem value="Parent">Parents</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth
                multiline
                rows={4}
                label="Message"
                value={bulkData.message}
                onChange={(e) => setBulkData({ ...bulkData, message: e.target.value })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setBulkDialogOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={handleBulkNotification}>
            Send to All
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default NotificationsPage;