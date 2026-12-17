import "../../styles/Alerts.css";

function Alerts({ mensaje , tipo = "error" }) {
  if (!mensaje) return null; // Si no hay mensaje, no dibuja nada
   // Determinamos la clase CSS según el tipo
  let claseCSS = "alert-error";
  if (tipo === "exito") claseCSS = "alert-exito";
  if (tipo === "warning") claseCSS = "alert-warning";
  if (tipo === "danger") claseCSS = "alert-danger";
  return <div className={`alert-mensaje ${claseCSS}`}>{mensaje}</div>;
 
}
export default Alerts;