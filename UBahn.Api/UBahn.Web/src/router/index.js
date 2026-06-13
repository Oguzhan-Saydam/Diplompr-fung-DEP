import { createRouter, createWebHistory } from 'vue-router';

import NetworkView from '../views/NetworkView.vue';
import TripSearchView from '../views/TripSearchView.vue';
import AdminView from '../views/AdminView.vue';

const routes = [
  {
    path: '/',
    redirect: '/network'
  },
  {
    path: '/network',
    name: 'network',
    component: NetworkView
  },
  {
    path: '/trip',
    name: 'trip',
    component: TripSearchView
  },
  {
    path: '/admin',
    name: 'admin',
    component: AdminView
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

export default router;