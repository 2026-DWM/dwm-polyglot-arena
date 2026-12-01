import { Card } from "@/components/ui/card";
import { es } from "@/i18n/es";

/** Página provisional de las secciones que aún no existen: el título lo pone la barra superior. */
export function SectionPlaceholder() {
  return (
    <div className="mx-auto max-w-[1080px] px-10 py-8 max-[860px]:px-4 min-[521px]:max-[860px]:px-6">
      <Card>
        <p className="text-text2">{es.placeholder.body}</p>
      </Card>
    </div>
  );
}
