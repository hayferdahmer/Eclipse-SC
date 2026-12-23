import { useEffect, useState } from "react";
import { invoke } from "@tauri-apps/api/core";
import type { AppInfo } from "./lib/app-info";
import { connectionLabel } from "./lib/app-info";

type Page = "dashboard" | "system" | "startup" | "settings" | "about";

const navigation: { id: Page; label: string; icon: string }[] = [
  { id: "dashboard", label: "Обзор", icon: "◫" },
  { id: "system", label: "Система", icon: "⌘" },
  { id: "startup", label: "Автозагрузка", icon: "↗" },
  { id: "settings", label: "Настройки", icon: "⚙" },
  { id: "about", label: "О приложении", icon: "ⓘ" },
];

export default function App() {
  const [page, setPage] = useState<Page>("dashboard");
  const [appInfo, setAppInfo] = useState<AppInfo | null>(null);
  const [nativeAvailable, setNativeAvailable] = useState(false);

  useEffect(() => {
    let active = true;

    invoke<AppInfo>("get_app_info")
      .then((info) => {
        if (active) {
          setAppInfo(info);
          setNativeAvailable(true);
        }
      })
      .catch(() => {
        if (active) {
          setNativeAvailable(false);
        }
      });

    return () => {
      active = false;
    };
  }, []);

  const title =
    page === "dashboard"
      ? "Обзор системы"
      : page === "about"
        ? "О приложении"
        : navigation.find((item) => item.id === page)?.label ?? "Eclipse SC";

  return (
    <main className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-mark">E</div>
          <div>
            <div className="brand-name">ECLIPSE <span>SC</span></div>
            <div className="brand-caption">SYSTEM CARE</div>
          </div>
        </div>

        <div className="nav-caption">РАБОЧЕЕ ПРОСТРАНСТВО</div>
        <nav className="navigation" aria-label="Основная навигация">
          {navigation.map((item) => (
            <button
              className={page === item.id ? "nav-item active" : "nav-item"}
              key={item.id}
              onClick={() => setPage(item.id)}
              type="button"
            >
              <span className="nav-icon" aria-hidden="true">{item.icon}</span>
              <span>{item.label}</span>
              {item.id === "startup" && <span className="nav-tag">READ ONLY</span>}
            </button>
          ))}
        </nav>

        <div className="sidebar-bottom">
          <div className="sidebar-status">
            <span className={nativeAvailable ? "status-dot online" : "status-dot"} />
            <span>{nativeAvailable ? "Ядро подключено" : "Ожидание ядра"}</span>
          </div>
          <div className="sidebar-version">Eclipse SC {appInfo?.version ?? "0.1.0"}</div>
        </div>
      </aside>

      <section className="workspace">
        <header className="topbar">
          <div className="breadcrumb"><span>Рабочее пространство</span><b>/</b>{title}</div>
          <div className="topbar-right">
            <span className="environment-label">WINDOWS DESKTOP</span>
            <span className="avatar">SC</span>
          </div>
        </header>

        <div className="page-content">
          {page === "dashboard" ? (
            <>
              <div className="page-heading">
                <div>
                  <div className="eyebrow">СОСТОЯНИЕ УСТРОЙСТВА</div>
                  <h1>Обзор системы</h1>
                  <p>Основная информация о компьютере — без скрытых изменений.</p>
                </div>
                <div className="connection-pill">
                  <span className={nativeAvailable ? "status-dot online" : "status-dot"} />
                  {connectionLabel(nativeAvailable)}
                </div>
              </div>

              <section className="welcome-panel">
                <div className="welcome-copy">
                  <div className="welcome-kicker">ECLIPSE SYSTEM CARE</div>
                  <h2>Контроль начинается<br />с понимания.</h2>
                  <p>Собираем основу для точной и безопасной диагностики Windows.</p>
                </div>
                <div className="orbital-art" aria-hidden="true">
                  <div className="orbit orbit-one" />
                  <div className="orbit orbit-two" />
                  <div className="orb-core">E</div>
                  <div className="orb-glow" />
                </div>
                <div className="welcome-footer"><span>01</span> БАЗОВАЯ ДИАГНОСТИКА <i /> БЕЗОПАСНОСТЬ ПО УМОЛЧАНИЮ</div>
              </section>

              <div className="section-heading">
                <div><h2>Ресурсы системы</h2><p>Показатели появятся после подключения системных провайдеров.</p></div>
                <span className="live-label"><i /> ОЖИДАЕТ ДАННЫЕ</span>
              </div>

              <div className="metrics-grid">
                {[
                  { label: "ПРОЦЕССОР", name: "CPU", detail: "Загрузка процессора" },
                  { label: "ПАМЯТЬ", name: "RAM", detail: "Использование памяти" },
                  { label: "ХРАНИЛИЩЕ", name: "DISK", detail: "Состояние накопителей" },
                ].map((metric) => (
                  <article className="metric-card" key={metric.name}>
                    <div className="metric-top"><span>{metric.label}</span><span className="metric-icon">{metric.name === "CPU" ? "⌁" : metric.name === "RAM" ? "▤" : "◫"}</span></div>
                    <div className="metric-value">—<small> недоступно</small></div>
                    <div className="metric-detail">{metric.detail}</div>
                    <div className="metric-track"><span /></div>
                    <div className="metric-foot">Ожидание реализации провайдера</div>
                  </article>
                ))}
              </div>

              <div className="notice">
                <span className="notice-icon">i</span>
                <div><strong>Каркас приложения запущен</strong><p>Это начальная сборка. Системные показатели, автозагрузка и настройки ещё не подключены; значения не подменяются демонстрационными данными.</p></div>
              </div>
            </>
          ) : page === "about" ? (
            <div className="page-heading"><div><div className="eyebrow">ИНФОРМАЦИЯ</div><h1>О приложении</h1><p>{appInfo?.productName ?? "Eclipse SC"} · версия {appInfo?.version ?? "0.1.0"}</p></div></div>
          ) : (
            <div className="coming-soon">
              <div className="coming-icon">◈</div>
              <div className="eyebrow">СЛЕДУЮЩИЙ ЭТАП РАЗРАБОТКИ</div>
              <h1>{title}</h1>
              <p>Этот раздел входит в план Eclipse SC 1.0.0, но пока не реализован.</p>
              <span>ФУНКЦИЯ ЕЩЁ НЕ ДОСТУПНА</span>
            </div>
          )}
        </div>
      </section>
    </main>
  );
}
