const grouped = new Intl.NumberFormat("es-ES", { useGrouping: "always" });

/** Formatea un entero con separador de miles español (1240 → «1.240»). */
export function formatNumber(value: number): string {
  return grouped.format(value);
}
