import { redirect } from "next/navigation";

// El idioma va siempre explícito en la URL: la raíz lleva al curso por defecto.
export default function Home() {
  redirect("/en/actividades");
}
