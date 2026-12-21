"use client";

import { useEffect, useState } from "react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Switch } from "@/components/ui/switch";
import { es } from "@/i18n/es";
import { useSettings, useUpdateSettings } from "@/lib/api/hooks";
import { xp, type ThemeMode } from "@/lib/api/types";
import { cn } from "@/lib/cn";

const THEMES: ThemeMode[] = ["Sistema", "Claro", "Oscuro"];

function applyThemeToDocument(theme: ThemeMode) {
  const root = document.documentElement;
  if (theme === "Claro") root.setAttribute("data-theme", "light");
  else if (theme === "Oscuro") root.setAttribute("data-theme", "dark");
  else root.removeAttribute("data-theme");
  try { window.localStorage.setItem("tilde_theme_mode", theme); window.dispatchEvent(new Event("tilde-theme-change")); } catch {}
}

export default function AjustesPage() {
  const { data: settings, isLoading, error } = useSettings();
  const updateSettings = useUpdateSettings();
  const [goalDraft, setGoalDraft] = useState<string | null>(null);
  const [savedNotice, setSavedNotice] = useState(false);

  useEffect(() => {
    if (settings) {
      applyThemeToDocument(settings.theme);
    }
  }, [settings]);

  const goalInput = goalDraft ?? (settings ? String(settings.dailyGoalXp) : "50");

  async function patch(data: Parameters<typeof updateSettings.mutateAsync>[0]) {
    setSavedNotice(false);
    const updated = await updateSettings.mutateAsync(data);
    applyThemeToDocument(updated.theme);
    setGoalDraft(null);
    setSavedNotice(true);
  }

  return (
    <div className="mx-auto max-w-[720px] px-10 pt-8 pb-16 max-[860px]:px-4 max-[860px]:pt-5">
      {isLoading ? <p className="text-text2">{es.common.loading}</p> : null}

      {error ? (
        <Card>
          <h2 className="text-lg font-bold">{es.common.errorTitle}</h2>
          <p className="mt-1 text-sm text-text2">{es.common.apiOfflineHint}</p>
        </Card>
      ) : null}

      {settings ? (
        <div className="flex flex-col gap-5">
          {/* Tema claro / oscuro / sistema (TEM-R01, TEM-R02) */}
          <Card>
            <h2 className="text-lg font-bold">{es.settings.appearance}</h2>
            <p className="mt-1 text-sm text-text2">{es.settings.themeDescription}</p>
            <div className="mt-4 flex flex-wrap gap-2">
              {THEMES.map((theme) => {
                const active = settings.theme === theme;
                return (
                  <button
                    key={theme}
                    type="button"
                    aria-pressed={active}
                    onClick={() => patch({ theme })}
                    className={cn(
                      "inline-flex h-11 items-center rounded-md border px-5 text-[15px] font-semibold transition-colors",
                      active
                        ? "border-cta bg-cta text-cta-text"
                        : "border-border bg-transparent text-text hover:border-text2",
                    )}
                  >
                    {es.settings.themes[theme]}
                  </button>
                );
              })}
            </div>
          </Card>

          {/* Los tres interruptores del moodboard */}
          <Card className="flex flex-col gap-4">
            <h2 className="text-lg font-bold">{es.settings.studySection}</h2>
            <Switch
              id="sw-reminder"
              checked={settings.dailyReminder}
              onChange={(checked) => patch({ dailyReminder: checked })}
              label={es.settings.dailyReminder}
              description={es.settings.dailyReminderDesc}
            />
            <Switch
              id="sw-sound"
              checked={settings.soundEffects}
              onChange={(checked) => patch({ soundEffects: checked })}
              label={es.settings.soundEffects}
              description={es.settings.soundEffectsDesc}
            />
            <Switch
              id="sw-focus"
              checked={settings.focusMode}
              onChange={(checked) => patch({ focusMode: checked })}
              label={es.settings.focusMode}
              description={es.settings.focusModeDesc}
            />
          </Card>

          {/* Privacidad y meta diaria */}
          <Card className="flex flex-col gap-5">
            <h2 className="text-lg font-bold">{es.settings.privacySection}</h2>
            <Switch
              id="sw-ranking"
              checked={settings.showInRanking}
              onChange={(checked) => patch({ showInRanking: checked })}
              label={es.settings.showInRanking}
              description={es.settings.showInRankingDesc}
            />
            <div className="flex flex-wrap items-end gap-3">
              <div className="w-40">
                <label
                  htmlFor="daily-goal-input"
                  className="mb-1.5 block text-[13px] font-semibold text-text2"
                >
                  {es.settings.dailyGoalLabel}
                </label>
                <Input
                  id="daily-goal-input"
                  type="number"
                  min={10}
                  max={500}
                  value={goalInput}
                  onChange={(e) => setGoalDraft(e.target.value)}
                />
              </div>
              <Button
                disabled={updateSettings.isPending}
                onClick={() => patch({ dailyGoalXp: xp(Number(goalInput)) })}
              >
                {es.settings.save}
              </Button>
            </div>

            {savedNotice ? (
              <p className="text-sm font-semibold text-text">{es.settings.dailyGoalSaved}</p>
            ) : null}
            {updateSettings.error ? (
              <p className="text-sm font-medium text-error">{updateSettings.error.message}</p>
            ) : null}
          </Card>
        </div>
      ) : null}
    </div>
  );
}
