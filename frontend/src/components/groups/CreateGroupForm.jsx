import { useState } from "react";
import Input from "../ui/Input";
import Button from "../ui/Button";

function CreateGroupForm({ busy, onCreate }) {
  const [name, setName] = useState("");

  async function submit(event) {
    event.preventDefault();
    const cleanName = name.trim();
    if (!cleanName) return;
    if (await onCreate(cleanName)) setName("");
  }

  return (
    <form className="group-create-form" onSubmit={submit}>
      <Input
        label="New group name"
        placeholder="Familia García"
        value={name}
        onChange={(event) => setName(event.target.value)}
      />
      <Button type="submit" texto={busy ? "Creating..." : "Create group"} disabled={busy || !name.trim()} />
    </form>
  );
}

export default CreateGroupForm;
