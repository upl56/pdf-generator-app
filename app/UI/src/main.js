import { createApp } from "vue";
import withUUID from "vue-uuid";
import mitt from "mitt";

import App from "./App.vue";
import router from "./router";


import "./assets/styles/index.css";


const app = withUUID(createApp(App));
// app.component("v-select", vSelect);
const emitter = mitt();

  app.config.globalProperties.IS_TEST = true;

app.use(router);

app.provide("emitter", emitter);

app.mount("#app");
