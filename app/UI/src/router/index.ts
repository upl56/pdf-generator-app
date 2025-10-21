import { createRouter, createWebHistory } from "vue-router";
// Minimal routing: root shows Generator; everything else redirects to root

const router = createRouter({
  history: createWebHistory("/"),
  routes: [
    {
      path: "/",
      name: "Home",
      meta: { allowAnonymous: true, authRequired: false },
      component: () => import("../views/Generator.vue"),
    },
    {
      path: "/:pathMatch(.*)*",
      redirect: "/",
    },
  ],
});

export default router;
