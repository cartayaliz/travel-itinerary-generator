import { Component } from "react";
import Button from "./Button";
import Alerts from "./Alerts";

/**
 * Componente Error Boundary que captura errores de JavaScript en cualquier
 * componente hijo, registra el error y muestra una UI de fallback en lugar
 * de dejar la página en blanco.
 */
class ErrorBoundary extends Component {
    constructor(props) {
        super(props);
        this.state = { hasError: false, error: null, errorInfo: null };
    }

    static getDerivedStateFromError(error) {
        return { hasError: true, error };
    }

    componentDidCatch(error, errorInfo) {
        this.setState({ errorInfo });
        console.error("ErrorBoundary capturó un error:", error, errorInfo);
    }

    resetErrorBoundary = () => {
        this.setState({ hasError: false, error: null, errorInfo: null });
    };

    render() {
        if (this.state.hasError) {
            return (
                <div
                    style={{
                        padding: "2rem",
                        textAlign: "center",
                        background: "#fff0f0",
                        border: "1px solid #ffcccc",
                        borderRadius: "8px",
                        color: "#721c24",
                    }}
                >
                    <h2>Ocurrió un error</h2>
                    <Alerts
                        mensaje={
                            this.state.error?.message ||
                            "Se produjo un error inesperado al renderizar este componente."
                        }
                    />
                    <p>
                        Detalles:{this.state.errorInfo?.componentStack ?? ""}
                    </p>
                    <Button
                        texto="Intentar de nuevo"
                        onClick={this.resetErrorBoundary}
                    />
                    <Button
                        texto="Volver al inicio"
                        onClick={() => window.location.reload()}
                    />
                </div>
            );
        }

        return this.props.children;
    }
}

export default ErrorBoundary;
