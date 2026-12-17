import { useNavigate } from "react-router-dom";
import DashboardSidebar from "../dashboard/DashboardSidebar";
import Button from "../ui/Button";


/**
 * Define la navegación lateral para los 6 reportes analíticos.
 */
function ReportsSidebar({ activeTab, onTabChange }) {
  const navigate = useNavigate(); 
  const items = [
    {
      id: "RF01",
      label: "Generated Itineraries",
      active: activeTab === "RF01",
      onClick: () => onTabChange("RF01"),
    },
    {
      id: "RF02",
      label: "Most Used Activities",
      active: activeTab === "RF02",
      onClick: () => onTabChange("RF02"),
    },
    {
      id: "RF03",
      label: "Validation Audit",
      active: activeTab === "RF03",
      onClick: () => onTabChange("RF03"),
    },
    {
      id: "RF04",
      label: "Satisfaction & Effort",
      active: activeTab === "RF04",
      onClick: () => onTabChange("RF04"),
    },
    {
      id: "RF05",
      label: "Inter-package Comparison",
      active: activeTab === "RF05",
      onClick: () => onTabChange("RF05"),
    },
    {
      id: "RF06",
      label: "Advanced Analysis",
      active: activeTab === "RF06",
      onClick: () => onTabChange("RF06"),
    },
  ];

  return (
    <DashboardSidebar
      title="Reports Menu"
      items={items}
      footer={
        <Button 
          texto="Back to Dashboard" 
          onClick={() => navigate("/jefe/dashboard")} 
          className="btn-primary"
        />
      }


    />
  );
}

export default ReportsSidebar;