import Button from "../ui/Button";

function ItineraryModal({ itinerario, onClose }) {
  if (!itinerario) return null;

  // Simulamos las paradas (luego vendrán del backend)
  const paradas = [
    { id: 1, nombre: "Malecón Walk", hora: "09:00", esfuerzo: "Bajo" },
    { id: 2, nombre: "Museum Visit", hora: "11:00", esfuerzo: "Medio" },
    { id: 3, nombre: "Lunch at Old Havana", hora: "13:00", esfuerzo: "Bajo" },
  ];

  return (
    <div style={{
      position: 'fixed', top: 0, left: 0, width: '100%', height: '100%', 
      backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
    }}>
      <div style={{ background: 'white', padding: '2rem', borderRadius: '12px', width: '90%', maxWidth: '600px', maxHeight: '80vh', overflowY: 'auto' }}>
        <h2>Stops for: {itinerario.name}</h2>
        <p style={{ color: '#666', marginBottom: '1rem' }}>Guide: {itinerario.guide}</p>
        
        <ul style={{ listStyle: 'none', padding: 0 }}>
          {paradas.map((parada, index) => (
            <li key={parada.id} style={{ padding: '10px', borderBottom: '1px solid #eee' }}>
              <strong>{index + 1}. {parada.nombre}</strong> - {parada.hora} 
              <span className={`effort-badge ${parada.esfuerzo === 'Bajo' ? 'effort-low' : 'effort-medium'}`} style={{ marginLeft: '10px' }}>
                {parada.esfuerzo}
              </span>
            </li>
          ))}
        </ul>

        <div style={{ marginTop: '1.5rem', textAlign: 'right' }}>
          <Button texto="Close" onClick={onClose} />
        </div>
      </div>
    </div>
  );
}

export default ItineraryModal;