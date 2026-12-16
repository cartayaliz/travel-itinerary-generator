import { useMemo, useState } from "react";

/**
 * Tabla reutilizable con ordenamiento ascendente y descendente.
 *
 * columns:
 * - key: identificador de la columna.
 * - label: texto del encabezado.
 * - type: "number", "date" o "text".
 * - sortValue: función opcional para definir el valor de ordenamiento.
 * - render: función opcional para personalizar la celda.
 */
function SortableTable({
  columns,
  data,
  rowKey,
  emptyMessage = "No records found.",
  tableClassName = "reports-table",
}) {
  const [sortConfig, setSortConfig] = useState({
    key: null,
    direction: "asc",
  });

  const handleSort = (column) => {
    if (column.sortable === false) return;

    setSortConfig((previous) => ({
      key: column.key,
      direction:
        previous.key === column.key && previous.direction === "asc"
          ? "desc"
          : "asc",
    }));
  };

  const sortedData = useMemo(() => {
    if (!sortConfig.key) return data;

    const column = columns.find(
      (item) => item.key === sortConfig.key
    );

    if (!column) return data;

    const getValue = (row) =>
      column.sortValue
        ? column.sortValue(row)
        : row[column.key];

    const compareValues = (a, b) => {
      // Los valores nulos siempre quedan al final.
      if (a == null && b == null) return 0;
      if (a == null) return 1;
      if (b == null) return -1;

      if (column.compare) {
        return column.compare(a, b);
      }

      if (column.type === "number") {
        return Number(a) - Number(b);
      }

      if (column.type === "date") {
        const dateA = new Date(a).getTime();
        const dateB = new Date(b).getTime();

        if (Number.isNaN(dateA)) return 1;
        if (Number.isNaN(dateB)) return -1;

        return dateA - dateB;
      }

      return String(a).localeCompare(String(b), undefined, {
        numeric: true,
        sensitivity: "base",
      });
    };

    return [...data].sort((rowA, rowB) => {
      const result = compareValues(
        getValue(rowA),
        getValue(rowB)
      );

      return sortConfig.direction === "asc"
        ? result
        : -result;
    });
  }, [data, columns, sortConfig]);

  return (
    <table
      className={tableClassName}
      style={{
        width: "100%",
        borderCollapse: "collapse",
        textAlign: "left",
      }}
    >
      <thead>
        <tr style={{ borderBottom: "2px solid #ddd" }}>
          {columns.map((column) => {
            const isActive = sortConfig.key === column.key;

            return (
              <th
                key={column.key}
                onClick={() => handleSort(column)}
                aria-sort={
                  isActive
                    ? sortConfig.direction === "asc"
                      ? "ascending"
                      : "descending"
                    : "none"
                }
                style={{
                  padding: "10px",
                  cursor:
                    column.sortable === false
                      ? "default"
                      : "pointer",
                  userSelect: "none",
                }}
                title={
                  column.sortable === false
                    ? ""
                    : "Click to sort"
                }
              >
                {column.label}

                {column.sortable !== false && (
                  <span style={{ marginLeft: "6px" }}>
                    {isActive
                      ? sortConfig.direction === "asc"
                        ? "↑"
                        : "↓"
                      : "↕"}
                  </span>
                )}
              </th>
            );
          })}
        </tr>
      </thead>

      <tbody>
        {sortedData.length === 0 ? (
          <tr>
            <td
              colSpan={columns.length}
              style={{
                padding: "10px",
                textAlign: "center",
              }}
            >
              {emptyMessage}
            </td>
          </tr>
        ) : (
          sortedData.map((row, index) => (
            <tr
              key={rowKey ? rowKey(row) : index}
              style={{ borderBottom: "1px solid #eee" }}
            >
              {columns.map((column) => (
                <td
                  key={column.key}
                  style={{
                    padding: "10px",
                    ...(column.cellStyle || {}),
                  }}
                >
                  {column.render
                    ? column.render(row)
                    : row[column.key] ?? "—"}
                </td>
              ))}
            </tr>
          ))
        )}
      </tbody>
    </table>
  );
}

export default SortableTable;
