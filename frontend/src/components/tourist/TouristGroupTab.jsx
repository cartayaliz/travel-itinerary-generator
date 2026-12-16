import "../../styles/groups.css";

function TouristGroupTab({ profile, loading, error }) {
  if (loading) return <section className="tourist-group-page"><p>Loading your travel group...</p></section>;
  if (error) return <section className="tourist-group-page"><p className="group-warning">{error}</p></section>;

  const groupName = profile?.grupoNombre ?? profile?.GrupoNombre;
  const members = profile?.companerosDeGrupo ?? profile?.CompanerosDeGrupo ?? [];

  return (
    <section className="tourist-group-page">
      <header className="tourist-group-page__header">
        <div>
          <p className="tourist-group-page__eyebrow">YOUR TRAVEL GROUP</p>
          <h2>{groupName || "You are not in a group yet"}</h2>
          <p>{groupName
            ? "These are the people who share your travel group."
            : "Your guide can add you to a travel group when organizing the trip."}</p>
        </div>
        {groupName && <span className="tourist-group-count">{members.length + 1} members</span>}
      </header>

      {groupName ? (
        <div className="tourist-group-members">
          <article className="tourist-group-member tourist-group-member--you">
            <span className="tourist-group-member__avatar">YOU</span>
            <span className="tourist-group-member__info">
              <strong>{profile?.nombre ?? profile?.Nombre}</strong>
              <small>@{profile?.userName ?? profile?.UserName}</small>
            </span>
            <span className="tourist-group-member__tag">You</span>
          </article>
          {members.map((member) => {
            const id = member.usuarioID ?? member.UsuarioID;
            const name = member.nombre ?? member.Nombre;
            const username = member.userName ?? member.UserName;
            const initials = name.split(/\s+/).slice(0, 2).map((part) => part[0]).join("").toUpperCase();
            return (
              <article className="tourist-group-member" key={id}>
                <span className="tourist-group-member__avatar">{initials}</span>
                <span className="tourist-group-member__info">
                  <strong>{name}</strong>
                  <small>@{username}</small>
                </span>
              </article>
            );
          })}
          {members.length === 0 && <p className="group-empty">You are the only member of this group so far.</p>}
        </div>
      ) : (
        <div className="tourist-group-empty">
          <span aria-hidden="true">👥</span>
          <p>Your group and its members will appear here once you are added.</p>
        </div>
      )}
    </section>
  );
}

export default TouristGroupTab;
