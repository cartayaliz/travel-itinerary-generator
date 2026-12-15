import { useId } from "react";

function Select({label="Seleccionar", value, onChange, options, required = false }) 
{
    const selectId = useId();

    return(
        <div className="form-group">
      <label htmlFor={selectId}>{label}</label>
      <select id={selectId} value={value} onChange={onChange} required={required} className="select-rol" >
        {/*recorre la lista de opciones y crea un <option> por cada una*/}
        {options.map((opcion) => (
          <option key={opcion.value} value={opcion.value}>
            {opcion.label}
          </option>
        ))}
      </select>
    </div>
    );
}
export default Select;