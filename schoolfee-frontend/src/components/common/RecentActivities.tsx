import React from 'react';
import { Box, Typography, List, ListItem, ListItemText, Chip } from '@mui/material';

interface Activity {
  id: number;
  type: 'ticket' | 'payment' | 'notification';
  title: string;
  description: string;
  timestamp: string;
  status?: string;
}

interface RecentActivitiesProps {
  activities: Activity[];
}

const RecentActivities: React.FC<RecentActivitiesProps> = ({ activities }) => {
  if (activities.length === 0) {
    return (
      <Box textAlign="center" py={4}>
        <Typography variant="h6" color="textSecondary">
          Recent Activities
        </Typography>
        <Typography color="textSecondary" sx={{ mt: 1 }}>
          No recent tickets
        </Typography>
        <Typography color="success.main" sx={{ mt: 1, fontWeight: 'bold' }}>
          All caught up!
        </Typography>
      </Box>
    );
  }

  return (
    <Box>
      <Typography variant="h6" gutterBottom>
        Recent Activities
      </Typography>
      <List>
        {activities.map((activity) => (
          <ListItem key={activity.id} divider>
            <ListItemText
              primary={activity.title}
              secondary={
                <Box>
                  <Typography variant="body2" color="textSecondary">
                    {activity.description}
                  </Typography>
                  <Box display="flex" alignItems="center" gap={1} mt={1}>
                    <Typography variant="caption" color="textSecondary">
                      {new Date(activity.timestamp).toLocaleString()}
                    </Typography>
                    {activity.status && (
                      <Chip label={activity.status} size="small" />
                    )}
                  </Box>
                </Box>
              }
            />
          </ListItem>
        ))}
      </List>
    </Box>
  );
};

export default RecentActivities;