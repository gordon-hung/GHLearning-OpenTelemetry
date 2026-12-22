import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import elementPlus from 'element-plus'
import 'element-plus/dist/index.css'

// OpenTelemetry 相關導入
import { context, propagation, trace } from '@opentelemetry/api';
import { ConsoleSpanExporter, SimpleSpanProcessor, TracerProvider } from '@opentelemetry/sdk-trace';
import { OTLPTraceExporter } from '@opentelemetry/exporter-trace-otlp-http';
import { registerInstrumentations } from '@opentelemetry/instrumentation';
import { ZoneContextManager } from '@opentelemetry/context-zone';
import { B3Propagator } from '@opentelemetry/propagator-b3';
import { DocumentLoadInstrumentation } from '@opentelemetry/instrumentation-document-load';
//import { getWebAutoInstrumentations } from '@opentelemetry/auto-instrumentations-web';
import { resourceFromAttributes } from '@opentelemetry/resources';

// 設置資源屬性
const resource = resourceFromAttributes({
     "service.name": 'opentelemetry-sample-web',
     "service.version": '1.0.0',
     "telemetry.sdk.language": 'javascript',
     "telemetry.sdk.name": 'opentelemetry',
});

// 初始化 OpenTelemetry Tracer
const provider = new TracerProvider({
  resource:resource,
  // 使用 SimpleSpanProcessor 並將其加入提供者配置
  spanProcessors: [
    new SimpleSpanProcessor({ exporter: new OTLPTraceExporter({
      url: 'http://localhost:4318/v1/traces' }) }),
    new SimpleSpanProcessor({ exporter: new ConsoleSpanExporter() })
  ]
});

// 註冊提供者
trace.setGlobalTracerProvider(provider);
// ZoneContextManager 支援非同步操作，需先啟用
context.setGlobalContextManager(new ZoneContextManager().enable());
propagation.setGlobalPropagator(new B3Propagator());

// Registering instrumentations
registerInstrumentations({
  instrumentations: [
    //getWebAutoInstrumentations({
          // load custom configuration for xml-http-request instrumentation
          //'@opentelemetry/instrumentation-xml-http-request': {
           // clearTimingResources: true,
          //},
       // }),
    new DocumentLoadInstrumentation()
  ],
});

const app = createApp(App)
app.use(elementPlus)
app.use(router)
app.mount('#app')