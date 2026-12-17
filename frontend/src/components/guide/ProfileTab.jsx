function ProfileTab() {
  const guiaId = sessionStorage.getItem("usuarioID") || "N/A";
  const guiaNombre = sessionStorage.getItem("nombre") || "Tour Guide";
  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>My Profile</h2>
      </div>
      <div className="form-container" style={{ marginTop: "1rem" }}>
        <p><strong>ID:</strong> {guiaId}</p>
        <p><strong>Name:</strong> {guiaNombre} </p>
        <p><strong>Role:</strong> Tour Guide</p>
      </div>
    </section>
  );
}
export default ProfileTab;