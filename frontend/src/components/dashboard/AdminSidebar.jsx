import DashboardSidebar from "./DashboardSidebar";
import Button from "../ui/Button";

function AdminSidebar({ activeTab, onTabChange, onLogout }) {
  const items = [
    {
      id: "users",
      label: "Users",
      active: activeTab === "users",
      onClick: () => onTabChange("users"),
    },
  ];

  return (
    <DashboardSidebar
      title="Admin Menu"
      items={items}
      footer={<Button texto="Logout" onClick={onLogout} />}
    />
  );
}

export default AdminSidebar;