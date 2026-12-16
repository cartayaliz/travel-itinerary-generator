import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from "recharts";

function BarGraph({
  data,
  title,
  xAxisKey = "name",
  series,
}) {
  // Compatibilidad con los reportes que utilizan una sola serie.
  const barras = series || [
    {
      dataKey: "total",
      name: "Cantidad",
      fill: "#764ba2",
    },
  ];

  return (
    <div style={{ width: "100%", height: 350, marginTop: "2rem" }}>
      <h3
        style={{
          textAlign: "center",
          marginBottom: "1rem",
          color: "#333",
        }}
      >
        {title}
      </h3>

      <ResponsiveContainer width="100%" height="100%">
        <BarChart data={data}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey={xAxisKey} />
          <YAxis allowDecimals={false} />
          <Tooltip />
          <Legend />

          {barras.map((barra) => (
            <Bar
              key={barra.dataKey}
              dataKey={barra.dataKey}
              name={barra.name}
              fill={barra.fill}
            />
          ))}
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}

export default BarGraph;
