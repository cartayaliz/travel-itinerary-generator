import Button from "./Button";

/**
 * Modal genérico para confirmar acciones (especialmente destructivas).
 */
function ConfirmModal({ 
  title = "¿Estás seguro?", 
  message, 
  onConfirm, 
  onCancel, 
  confirmText = "Sí, continuar", 
  cancelText = "Cancelar",
  isDestructive = false ,
  children
}) {
  return (
    <div style={{
      position: 'fixed', top: 0, left: 0, width: '100%', height: '100%',
      backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
    }}>
      <div style={{ background: 'white', padding: '2rem', borderRadius: '12px', width: '90%', maxWidth: '400px', textAlign: 'center' }}>
        <h3 style={{ marginTop: 0, color: '#333' }}>{title}</h3>
        
        {/* Si le pasamos children (como un Alerts), los muestra. Si no, muestra el texto normal. */}
        {children ? (
          <div style={{ margin: '1.5rem 0', textAlign: 'left' }}>{children}</div>
        ) : (
          <p style={{ color: '#666', marginBottom: '1.5rem' }}>{message}</p>
        )}
        
        <div style={{ display: 'flex', gap: '1rem', justifyContent: 'center' }}>
          <Button texto={cancelText} onClick={onCancel} />
          <Button 
            texto={confirmText} 
            onClick={onConfirm} 
            className={isDestructive ? "btn-delete" : "btn-primary"} 
          />
        </div>
      </div>
    </div>
  );
}

export default ConfirmModal;