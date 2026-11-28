# Decisiones de arquitectura de CeTe

## ADR 001 · Ventas, compras e inventario

**Contexto.** Una venta descuenta existencias y una recepción las aumenta. Ambas operaciones pueden competir por el mismo saldo.

**Decisión.** Ventas y Compras solicitan cambios mediante `IInventoryFacade`. Inventario aplica las reglas del saldo y registra el movimiento. Los servicios de consulta se mantienen separados de los comandos.

**Consecuencia.** Los contextos comparten identificadores e instantáneas de lectura a través de contratos. Al confirmar una venta, la salida de inventario, el pago y la boleta se guardan bajo la misma transacción. Las pruebas HTTP comprueban que dos ventas simultáneas no puedan llevarse la última unidad.

## ADR 002 · PostgreSQL y unidad de trabajo

**Contexto.** Varias empresas usan la misma API. Cada producto, movimiento y comprobante debe permanecer dentro de su empresa incluso cuando dos solicitudes llegan a la vez.

**Decisión.** Mantener PostgreSQL y EF Core con filtros por empresa, claves foráneas que incluyen `TenantId` y un `IUnitOfWork` compartido por los servicios que participan en la operación. Las operaciones críticas usan aislamiento serializable. Un conflicto de concurrencia se comunica mediante HTTP 409.

**Consecuencia.** El mismo esquema funciona con Docker Compose en local y PostgreSQL administrado en Render. `EnsureCreated` sirve para bases vacías. Los cambios posteriores de esquema requieren una estrategia de migraciones y respaldo.

## ADR 003 · Evento interno de venta confirmada

**Contexto.** Confirmar una venta es un hecho del negocio que puede interesar a otros contextos.

**Decisión.** El agregado `Sale` devuelve el evento `SaleConfirmed` después de validar sus líneas. Ventas llama a su manejador mediante un contrato. El adaptador de Notificaciones guarda el aviso en la tabla existente `Notifications` dentro de la misma unidad de trabajo. La clave `sale-confirmed:{saleId}` identifica el aviso dentro de la empresa.

**Consecuencia.** Si la transacción revierte, el aviso también revierte. Una solicitud repetida con el mismo UUID y cuerpo devuelve la venta que ya existe sin emitir el evento otra vez. El aviso queda disponible para una futura bandeja. El flujo actual es interno al proceso y no entrega mensajes externos.

Formato de referencia: [ADRs de Learning Center Platform](https://github.com/upc-pre-202620-1asi0730-ahsp/learning-center-platform/blob/main/docs/adrs.md).
