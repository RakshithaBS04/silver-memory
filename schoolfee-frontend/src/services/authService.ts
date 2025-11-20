import api from './api';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber: string;
  role: string;
}

export interface User {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  isApproved: boolean;
}

// Input sanitization helper
const sanitizeInput = (input: string): string => {
  return input.trim().replace(/[<>"'&]/g, '');
};

// Input validation helpers
const validateEmail = (email: string): boolean => {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return emailRegex.test(email) && email.length <= 254;
};

const validatePassword = (password: string): boolean => {
  return password.length >= 6 && password.length <= 128;
};

export const authService = {
  login: async (data: LoginRequest) => {
    // Input validation
    if (!validateEmail(data.email)) {
      throw new Error('Invalid email format');
    }
    if (!validatePassword(data.password)) {
      throw new Error('Invalid password format');
    }

    const formData = new FormData();
    formData.append('email', sanitizeInput(data.email));
    formData.append('password', data.password);
    
    const response = await api.post('/Auth/login', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  register: async (data: RegisterRequest) => {
    // Input validation
    if (!validateEmail(data.email)) {
      throw new Error('Invalid email format');
    }
    if (!validatePassword(data.password)) {
      throw new Error('Invalid password format');
    }

    const formData = new FormData();
    Object.entries(data).forEach(([key, value]) => {
      if (typeof value === 'string') {
        formData.append(key, sanitizeInput(value));
      } else {
        formData.append(key, value);
      }
    });
    
    const response = await api.post('/Auth/register', formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  },

  getCurrentUser: (): User | null => {
    try {
      const user = localStorage.getItem('user');
      return user ? JSON.parse(user) : null;
    } catch (error) {
      console.error('Error parsing user data:', error);
      localStorage.removeItem('user');
      return null;
    }
  },

  logout: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  }
};