
/**
 * Botón compartido para formularios y acciones de la aplicación.
 */
function Button({
    texto,
    onClick,
    type = "button",
    className = "btn-primary",
    title,
    children,
    disabled = false,
}) {
    return (
        <button
            type={type}
            className={className}
            onClick={onClick}
            title={title}
            disabled={disabled}
        >
            {children ?? texto}
        </button>
    );
}

export default Button;
