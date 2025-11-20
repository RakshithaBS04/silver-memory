import api from './api';

export const notificationService = {
  // Get unread notification count
  getUnreadCount: () => {
    return api.get('/Notification/unread-count').catch(error => {
      console.error('Failed to get unread count:', error);
      return { data: { success: false, data: 0 } };
    });
  },
  
  // Get all notifications for user
  getNotifications: () => {
    return api.get('/Notification').catch(error => {
      console.error('Failed to get notifications:', error);
      return { data: { success: false, data: [] } };
    });
  },
  
  // Mark notification as read
  markAsRead: (id: number) => {
    if (!Number.isInteger(id) || id <= 0) {
      return Promise.reject(new Error('Invalid notification ID'));
    }
    return api.put(`/Notification/mark-read/${id}`).catch(error => {
      console.error('Failed to mark notification as read:', error);
      throw error;
    });
  },
  
  // Mark all notifications as read
  markAllAsRead: () => {
    return api.put('/Notification/mark-all-read').catch(error => {
      console.error('Failed to mark all notifications as read:', error);
      throw error;
    });
  },

  // Send ticket resolution notification
  sendTicketResolutionNotification: (ticketId: number) => {
    if (!Number.isInteger(ticketId) || ticketId <= 0) {
      return Promise.reject(new Error('Invalid ticket ID'));
    }
    return api.post(`/SupportTicket/notify-resolution/${ticketId}`).catch(error => {
      console.error('Failed to send ticket resolution notification:', error);
      throw error;
    });
  },
};