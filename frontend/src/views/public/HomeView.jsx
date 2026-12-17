import { Link } from "react-router-dom";
import Layout from "../../components/layout/Layout";

function HomeView() {
  return (
    <Layout>
      <div className="home-page">
        <section className="home-hero">
          <div className="home-hero__copy">
            <span className="home-eyebrow">Travel Itinerary Generator</span>

            <h2>
              Tu próximo viaje empieza con un <span>buen plan.</span>
            </h2>

            <p>
              Organiza tus actividades, construye itinerarios y disfruta de
              cada recorrido con una experiencia de planificación más sencilla.
            </p>

            <div className="home-hero__actions">
              <Link to="/login" className="home-button home-button--primary">
                Iniciar sesión
              </Link>
              <Link to="/register" className="home-button home-button--secondary">
                Crear una cuenta
              </Link>
            </div>

            <div className="home-hero__note">
              Todo lo que necesitas para empezar a organizar tu recorrido.
            </div>
          </div>

          <div className="home-hero__visual" aria-hidden="true">
            <div className="home-route-card">
              <div className="home-route-card__top">
                <span className="home-route-card__label">PLANIFICA A TU RITMO</span>
                <span className="home-route-card__pill">Tu recorrido</span>
              </div>

              <div className="home-route-step">
                <span className="home-route-step__dot" />
                <div>
                  <strong>Define tus actividades</strong>
                  <small>Elige qué quieres vivir</small>
                </div>
              </div>

              <div className="home-route-step">
                <span className="home-route-step__dot" />
                <div>
                  <strong>Organiza las paradas</strong>
                  <small>Construye un itinerario claro</small>
                </div>
              </div>

              <div className="home-route-step">
                <span className="home-route-step__dot" />
                <div>
                  <strong>Disfruta el recorrido</strong>
                  <small>Concéntrate en la experiencia</small>
                </div>
              </div>
            </div>
          </div>
        </section>

        <section className="home-features" aria-label="Ventajas de la plataforma">
          <article className="home-feature">
            <span className="home-feature__number">01</span>
            <h3>Planifica</h3>
            <p>Reúne las actividades que formarán parte de tu experiencia.</p>
          </article>

          <article className="home-feature">
            <span className="home-feature__number">02</span>
            <h3>Organiza</h3>
            <p>Consulta tus itinerarios y mantén tus recorridos ordenados.</p>
          </article>

          <article className="home-feature">
            <span className="home-feature__number">03</span>
            <h3>Comparte tu experiencia</h3>
            <p>Gestiona visitas, valoraciones y solicitudes desde tu cuenta.</p>
          </article>
        </section>
      </div>
    </Layout>
  );
}

export default HomeView;
