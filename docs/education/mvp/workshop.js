"use strict";
const crops = {
  basil: { name: "Базилик", seed: "seedBasil", duration: 60, yield: 3 },
  mint: { name: "Мята", seed: "seedMint", duration: 75, yield: 2 },
};
const names = {
  basil: "Базилик",
  mint: "Мята",
  seedBasil: "Саженец базилика",
  seedMint: "Саженец мяты",
  f1: "Обычное удобрение",
  f2: "Улучшенное удобрение",
  f3: "Премиальное удобрение",
  kitP: "Образец парацетамола",
  kitC: "Образец карбоната кальция",
};
const offers = { seedBasil: 5, seedMint: 7, f1: 10, f2: 20, f3: 35 };
const speed = { f1: 1.25, f2: 1.5, f3: 2 };
const recipes = {
  tonic: {
    name: "Настой базилика",
    ingredients: { basil: 2 },
    out: 1,
    pay: 25,
  },
  mix: {
    name: "Травяная смесь",
    ingredients: { basil: 1, mint: 2 },
    out: 2,
    pay: 60,
  },
  herb: {
    name: "Гербарий мяты",
    ingredients: { mint: 1 },
    out: 1,
    pay: 28,
    subject: "Ментол",
    question:
      "В молекуле ментола 10 атомов углерода, 20 водорода и один кислорода.",
    choices: ["C₁₀H₂₀O", "C₁₀H₁₆"],
    correct: 0,
  },
  para: {
    name: "Парацетамол",
    ingredients: { kitP: 1 },
    out: 1,
    pay: 30,
    subject: "Парацетамол",
    question:
      "В молекуле 8 атомов углерода, 9 водорода, один азота и 2 кислорода.",
    choices: ["C₈H₉NO₂", "C₉H₈O₄"],
    correct: 0,
  },
  chalk: {
    name: "Антацид с карбонатом кальция",
    ingredients: { kitC: 1 },
    out: 1,
    pay: 35,
    subject: "Карбонат кальция",
    question:
      "В формульной единице один атом кальция, один углерода и три кислорода.",
    choices: ["NaHCO₃", "CaCO₃"],
    correct: 1,
  },
};
for (const [id, r] of Object.entries(recipes)) names[id] = r.name;
const zones = {
  orders: [
    "Доска заказов",
    "Выберите заказ. Сырьё и готовые предметы можно накапливать заранее.",
  ],
  field: [
    "Теплица",
    "Посадите саженец и продвиньте время. В середине цикла растение ждёт полива.",
  ],
  lab: [
    "Лаборатория",
    "Выберите рецепт. Для учебных образцов сверьте состав с формулой на этикетке.",
  ],
  supply: [
    "Снабжение",
    "Закупите материалы за игровые монеты и заберите доставку на склад.",
  ],
};
const byId = (id) => document.getElementById(id);
const blankStock = () =>
  Object.fromEntries(Object.keys(names).map((key) => [key, 0]));
const startingCoins = 100;
function newSession() {
  return {
    coins: startingCoins,
    investment: 0,
    wing: null,
    stock: {
      ...blankStock(),
      seedBasil: 5,
      seedMint: 5,
      f1: 5,
      f2: 5,
      f3: 5,
      kitP: 1,
      kitC: 1,
    },
    beds: [null, null],
    queue: [],
    orders: [],
    active: null,
    errors: 0,
    answers: 0,
    correct: 0,
    spent: 0,
    earned: 0,
    logs: [
      "Занятие началось. Откройте карточку заказа или исследуйте мастерскую.",
    ],
  };
}
let s = newSession(),
  zone = "orders",
  recipe = "tonic",
  checked = null,
  reportOpen = false;
const action = (id, label, primary = false) =>
  '<button data-action="' +
  id +
  '"' +
  (primary ? ' class="primary"' : "") +
  ">" +
  label +
  "</button>";
const card = (title, text, controls) =>
  '<div class="card"><div><h4>' +
  title +
  "</h4><p>" +
  text +
  '</p></div><div class="controls">' +
  controls +
  "</div></div>";
function quantities(obj) {
  return Object.entries(obj)
    .map(([k, n]) => names[k] + " × " + n)
    .join(", ");
}
function stockView() {
  const items = Object.entries(s.stock).filter(([, n]) => n > 0);
  return (
    '<div class="pills">' +
    items
      .map(([id, n]) => "<span>" + names[id] + " <b>× " + n + "</b></span>")
      .join("") +
    "</div>"
  );
}
function note(message) {
  s.logs.push(message);
}
function reject(message) {
  s.errors++;
  note(message);
}
function move(which) {
  zone = which;
  reportOpen = false;
}
function reward(id) {
  return (
    recipes[id].pay + (s.wing === "analysis" && recipes[id].choices ? 5 : 0)
  );
}
function panelOrders() {
  return Object.entries(recipes)
    .map(([id, r]) =>
      card(
        r.name,
        quantities(r.ingredients) +
          " → " +
          r.out +
          " шт. &nbsp; / &nbsp; Награда " +
          reward(id) +
          " мон.",
        action(
          "take:" + id,
          s.active === id ? "Принят" : "Принять заказ",
          !s.active,
        ),
      ),
    )
    .join("");
}
function panelField() {
  const beds = s.beds
    .map((b, i) => {
      let content, buttons;
      if (!b) {
        content = "Свободна";
        buttons = Object.entries(crops)
          .map(([type, c]) =>
            action(
              "plant:" + i + ":" + type,
              "Посадить · " + c.name + " (" + s.stock[c.seed] + ")",
            ),
          )
          .join("");
      } else {
        const crop = crops[b.type],
          ready = b.t >= crop.duration;
        const wait = b.t >= crop.duration / 2 && !b.watered;
        content =
          crop.name +
          " · " +
          (ready ? "готово к сбору" : wait ? "нужен полив" : "растёт") +
          " · " +
          Math.floor((100 * b.t) / crop.duration) +
          "%";
        buttons =
          action("water:" + i, "Полить", wait) +
          action("harvest:" + i, "Собрать урожай", ready);
        if (!b.boost && !ready) {
          buttons +=
            '<div class="actions">' +
            Object.entries(speed)
              .map(([id, m]) =>
                action(
                  "feed:" + i + ":" + id,
                  "Удобрить ×" + m.toLocaleString("ru"),
                ),
              )
              .join("") +
            "</div>";
        } else if (b.boost) {
          content += " · ускорение ×" + speed[b.boost].toLocaleString("ru");
        }
      }
      return (
        '<div class="bed"><h4>Грядка ' +
        (i + 1) +
        "</h4><p>" +
        content +
        "</p>" +
        buttons +
        "</div>"
      );
    })
    .join("");
  return (
    beds +
    action("tick", "Ход роста · 15 секунд", true) +
    '<p class="small">Базилик созревает за 60 игровых секунд и даёт 3 единицы. Мята — за 75 секунд и даёт 2. Один тип удобрения на посадку.</p>'
  );
}
function panelLab() {
  const r = recipes[recipe];
  let html =
    '<label>Рецепт &nbsp;<select id="recipe">' +
    Object.entries(recipes)
      .map(
        ([id, v]) =>
          '<option value="' +
          id +
          '" ' +
          (id === recipe ? "selected" : "") +
          ">" +
          v.name +
          "</option>",
      )
      .join("") +
    "</select></label>";
  html +=
    '<div class="info"><h4>Ведомость материалов</h4><p>' +
    Object.entries(r.ingredients)
      .map(
        ([id, n]) => names[id] + " · нужно " + n + ", на складе " + s.stock[id],
      )
      .join("<br>") +
    "</p>Выход партии · " +
    r.out +
    " шт.</div>";
  if (r.choices) {
    const prompt = checked === recipe
      ? '<p>Этикетка проверена. Формула — <b>' + r.choices[r.correct] + '</b>.</p>'
      : '<p>' + r.question + ' Выберите формулу.</p><div class="actions">' +
        r.choices.map((formula, i) => action("answer:" + i, formula)).join("") +
        "</div>";
    html +=
      "<h3>Карточка · " +
      r.subject +
      "</h3>" + prompt;
  }
  return (
    html +
    action(
      "craft",
      recipe === "para" || recipe === "chalk"
        ? "Упаковать образец"
        : "Собрать партию",
      true,
    )
  );
}
function panelSupply() {
  const goods = Object.entries(offers)
    .map(([id, price]) =>
      card(
        names[id],
        (speed[id]
          ? "Скорость роста ×" + speed[id].toLocaleString("ru") + " · "
          : "") +
          "На складе " +
          s.stock[id],
        action("buy:" + id, "Купить · " + price + " мон."),
      ),
    )
    .join("");
  return (
    "<h3>Склад</h3>" +
    stockView() +
    '<div class="info"><h4>Доставка</h4><p>' +
    (s.queue.length
      ? s.queue.map((id) => names[id]).join(", ")
      : "Очередь пуста.") +
    "</p>" +
    action("claim", "Забрать доставку") +
    "</div><h3>Магазин</h3>" +
    goods +
    "<h3>Учебные комплекты</h3><p>Если исходный образец израсходован, возьмите новый в шкафу.</p>" +
    action("kit:kitP", "Выдать образец парацетамола") +
    " " +
    action("kit:kitC", "Выдать образец карбоната кальция")
  );
}
function report() {
  const completed = s.orders.map((id) => recipes[id].name);
  byId("report").innerHTML =
    "<h2>Отчёт занятия</h2><p>Выполнено заказов: " +
    completed.length +
    ". " +
    completed.join(" · ") +
    "</p><p>Старт " + startingCoins + " мон. + награды " +
    s.earned +
    " − закупки " +
    s.spent +
    " − вклад в станцию " +
    s.investment +
    " = остаток <b>" +
    s.coins +
    " мон.</b></p><p>Карточки формул: правильных ответов " +
    s.correct +
    " из " +
    s.answers +
    ". Всего отклонённых действий, включая неверные ответы: " +
    s.errors +
    ".</p><p>Крыло станции: " +
    (s.wing ? projects[s.wing].name : "ожидает открытия") +
    ".</p><h3>Остатки на складе</h3>" +
    stockView() +
    "<h3>Журнал действий</h3><ol>" +
    s.logs.map((l) => "<li>" + escapeText(l) + "</li>").join("") +
    '</ol><div class="actions">' +
    action("print", "Печать отчёта") +
    action("close", "Вернуться в мастерскую") +
    action("reset", "Новое занятие") +
    "</div>";
}
const projects = {
  botany: {
    name: "Ботаническая экспозиция",
    cost: 45,
    contracts: ["tonic", "herb"],
    benefit: "Откроется третья грядка.",
  },
  analysis: {
    name: "Аналитический кабинет",
    cost: 50,
    contracts: ["para", "chalk"],
    benefit: "Каждый следующий заказ с карточкой даст ещё 5 монет.",
  },
};
function station() {
  if (s.wing) {
    const p = projects[s.wing];
    return (
      '<p class="eyebrow">Станция восстановлена</p><h3>' +
      p.name +
      "</h3><p>" +
      (s.wing === "botany"
        ? "Третья грядка открыта."
        : "Надбавка за заказы с карточкой активна.") +
      " Мастерская продолжает работу.</p>"
    );
  }
  return (
    '<p class="eyebrow">Цель смены</p><h3>Откройте крыло станции</h3><p>Выберите одно направление. Сдайте оба заказа и вложите монеты в открытие.</p>' +
    Object.entries(projects)
      .map(
        ([id, p]) =>
          "<details " +
          (p.contracts.every((k) => s.orders.includes(k)) ? "open" : "") +
          "><summary>" +
          p.name +
          " · " +
          p.cost +
          " мон.</summary><ul>" +
          p.contracts
            .map(
              (k) =>
                "<li>" +
                recipes[k].name +
                " · " +
                (s.orders.includes(k) ? "сдан" : "ожидается") +
                "</li>",
            )
            .join("") +
          "</ul><p>" +
          p.benefit +
          "</p>" +
          action("invest:" + id, "Открыть крыло") +
          "</details>",
      )
      .join("")
  );
}
const panels = {
  orders: panelOrders,
  field: panelField,
  lab: panelLab,
  supply: panelSupply,
};
function render() {
  byId("station").innerHTML = station();
  byId("coins").textContent = s.coins + " мон.";
  byId("complete").textContent = s.orders.length;
  byId("nav").innerHTML = Object.entries(zones)
    .map(
      ([id, [name]]) =>
        '<button data-action="zone:' +
        id +
        '" aria-current="' +
        (id === zone) +
        '">' +
        name +
        "</button>",
    )
    .join("");
  byId("title").textContent = zones[zone][0];
  byId("intro").textContent = zones[zone][1];
  byId("panel").innerHTML = panels[zone]();
  const r = recipes[s.active];
  byId("active").innerHTML = r
    ? "<p><b>" +
      r.name +
      "</b><br>К сдаче " +
      r.out +
      " шт. · на складе " +
      s.stock[s.active] +
      "<br>Награда " +
      reward(s.active) +
      " мон.</p>" +
      action("deliver", "Сдать заказ", true) +
      " " +
      action("cancel", "Снять заказ")
    : "<p>Откройте доску и примите заказ.</p>";
  byId("message").textContent = s.logs.at(-1);
  paintGarden(s.beds, zone, s.wing);
  byId("position").textContent = "Вы здесь · " + zones[zone][0];
  byId("report").hidden = !reportOpen;
  if (reportOpen) report();
}
function grow() {
  const growing = s.beds.filter(
    (b) =>
      b &&
      b.t < crops[b.type].duration &&
      (b.watered || b.t < crops[b.type].duration / 2),
  );
  if (!growing.length) {
    reject("Сейчас рост невозможен. Проверьте полив и готовность урожая.");
    return;
  }
  for (const b of growing) {
    const max = crops[b.type].duration * (b.watered ? 1 : 0.5);
    b.t = Math.min(max, b.t + 15 * (speed[b.boost] || 1));
  }
  note("Прошёл один ход роста. Проверьте состояние грядок.");
}
function changeBed(op, index, id) {
  const b = s.beds[index],
    place = "Грядка " + (Number(index) + 1) + ". ";
  if (op === "plant") {
    if (b) return reject("Грядка занята.");
    if (!s.stock[crops[id].seed])
      return reject("Саженцы закончились. Купите и заберите доставку.");
    s.stock[crops[id].seed]--;
    s.beds[index] = { type: id, t: 0, watered: false, boost: null };
    return note(place + "Посажено растение: " + crops[id].name + ".");
  }
  if (!b) return reject("Сначала посадите растение.");
  const crop = crops[b.type];
  if (op === "water") {
    if (b.watered || b.t < crop.duration / 2)
      return reject("Растению пока не нужен полив.");
    b.watered = true;
    return note(place + "Запрос воды закрыт.");
  }
  if (op === "feed") {
    if (b.boost || b.t >= crop.duration)
      return reject("Удобрение сейчас неприменимо.");
    if (!s.stock[id]) return reject("Этого удобрения нет на складе.");
    s.stock[id]--;
    b.boost = id;
    return note(
      place +
        "Внесено удобрение. Скорость ×" +
        speed[id].toLocaleString("ru") +
        ".",
    );
  }
  if (b.t < crop.duration) return reject("Урожай ещё не созрел.");
  s.stock[b.type] += crop.yield;
  s.beds[index] = null;
  note(place + crop.name + " — собрано " + crop.yield + " ед.");
}
function run(command) {
  const [op, id, extra] = command.split(":");
  const r = recipes[recipe];
  switch (op) {
    case "zone":
      move(id);
      break;
    case "take":
      if (s.active)
        return reject(
          "Уже принят заказ. Сдайте или снимите его перед выбором следующего.",
        );
      s.active = id;
      return note("Принят заказ «" + recipes[id].name + "».");
    case "cancel":
      s.active = null;
      return note("Заказ снят. Материалы остались на складе.");
    case "deliver": {
      const order = recipes[s.active];
      if (!order) return;
      if (s.stock[s.active] < order.out)
        return reject(
          "Для сдачи не хватает готовых предметов. Проверьте рецепт в лаборатории.",
        );
      const pay = reward(s.active);
      s.stock[s.active] -= order.out;
      s.coins += pay;
      s.earned += pay;
      s.orders.push(s.active);
      s.active = null;
      return note(
        "Сдан заказ «" + order.name + "». Начислено " + pay + " монет.",
      );
    }
    case "invest": {
      let p = projects[id];
      if (s.wing) return reject("Крыло уже открыто.");
      if (!p.contracts.every((k) => s.orders.includes(k)))
        return reject("Для открытия сдайте оба указанных заказа.");
      if (s.coins < p.cost) return reject("Для открытия не хватает монет.");
      s.wing = id;
      s.coins -= p.cost;
      s.investment = p.cost;
      if (id === "botany") s.beds.push(null);
      return note(
        "Открыто крыло «" + p.name + "». Вложено " + p.cost + " монет.",
      );
    }
    case "tick":
      return grow();
    case "plant":
    case "water":
    case "feed":
    case "harvest":
      return changeBed(op, id, extra);
    case "buy":
      if (s.coins < offers[id])
        return reject("Недостаточно монет для покупки.");
      s.coins -= offers[id];
      s.spent += offers[id];
      s.queue.push(id);
      return note("Куплено: " + names[id] + ". Заберите доставку.");
    case "claim":
      if (!s.queue.length) return reject("В очереди нет покупок.");
      for (const item of s.queue) s.stock[item]++;
      s.queue = [];
      return note("Вся доставка перенесена на склад.");
    case "kit":
      if (s.stock[id]) return reject("Этот образец уже есть на складе.");
      s.stock[id]++;
      return note("Из учебного шкафа получен " + names[id].toLowerCase() + ".");
    case "answer":
      if (checked === recipe || !r.choices || !Object.hasOwn(r.choices, id)) return;
      s.answers++;
      if (Number(id) !== r.correct) {
        return reject(
          "Карточка «" + r.subject + "». Выбрана формула " + r.choices[id] +
          ". Формула не совпала. Проверьте символы элементов и количество атомов.",
        );
      }
      checked = recipe;
      s.correct++;
      return note(
        "Карточка «" +
          r.subject +
          "» проверена. Формула " +
          r.choices[r.correct] +
          ".",
      );
    case "craft": {
      if (r.choices && checked !== recipe)
        return reject("Сначала сверьте формулу на учебной карточке.");
      const missing = Object.entries(r.ingredients).filter(
        ([k, n]) => s.stock[k] < n,
      );
      if (missing.length)
        return reject(
          "Не хватает материалов: " +
            missing
              .map(([k, n]) => names[k] + " × " + (n - s.stock[k]))
              .join(", ") +
            ".",
        );
      for (const [k, n] of Object.entries(r.ingredients)) s.stock[k] -= n;
      s.stock[recipe] += r.out;
      checked = null;
      return note("Готова партия «" + r.name + "», " + r.out + " шт.");
    }
    case "print":
      return window.print();
    case "close":
      reportOpen = false;
      break;
    case "reset":
      if (
        window.confirm("Начать новое занятие? Журнал и запасы будут сброшены.")
      ) {
        s = newSession();
        clearSave();
        move("orders");
        recipe = "tonic";
        checked = null;
      }
      break;
  }
}
document.addEventListener("click", (event) => {
  const btn = event.target.closest("button");
  if (!btn) return;
  if (btn.id === "save") {
    saveSession();
    return;
  }
  if (btn.id === "open-report") {
    reportOpen = true;
    render();
    byId("report").scrollIntoView();
    byId("report").querySelector("button").focus({ preventScroll: true });
    return;
  }
  if (!btn.dataset.action) return;
  const cmd = btn.dataset.action;
  run(cmd);
  render();
  const next = document.querySelector('[data-action="' + cmd + '"]');
  if (next) next.focus({ preventScroll: true });
  else byId("title").focus({ preventScroll: true });
  if (cmd === "close" || (cmd === "reset" && !reportOpen))
    byId("title").scrollIntoView({ block: "center" });
});
document.addEventListener("change", (e) => {
  if (e.target.id === "recipe") {
    recipe = e.target.value;
    checked = null;
    render();
    byId("recipe").focus();
  }
});
window.addEventListener("beforeprint", report);
const saveKey = "orangery.workshop.session.v1";
function escapeText(value) {
  return value.replace(
    /[&<>]/g,
    (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;" })[c],
  );
}
function saveStatus(message) {
  const status = byId("save-state");
  status.textContent = message;
  status.hidden = false;
}
function saveSession() {
  try {
    localStorage.setItem(
      saveKey,
      JSON.stringify({ version: 1, session: s, zone, recipe, checked }),
    );
    saveStatus(
      "Смена сохранена на этом устройстве. После новых действий сохраните её ещё раз.",
    );
  } catch {
    saveStatus(
      "Браузер не смог записать смену. Можно продолжить игру и распечатать отчёт.",
    );
  }
}
function clearSave() {
  try {
    localStorage.removeItem(saveKey);
    saveStatus("Начата новая смена. Предыдущее сохранение удалено.");
  } catch {
    saveStatus("Начата новая смена. Браузер запретил доступ к сохранению.");
  }
}
function isValidSave(data) {
  if (
    data?.version !== 1 ||
    !Object.hasOwn(zones, data.zone) ||
    !Object.hasOwn(recipes, data.recipe)
  )
    return false;
  const v = data.session;
  if (
    !v ||
    !(v.wing === null || Object.hasOwn(projects, v.wing)) ||
    !(v.active === null || Object.hasOwn(recipes, v.active))
  )
    return false;
  const integer = (n) => Number.isSafeInteger(n) && n >= 0;
  if (
    ![
      "coins",
      "earned",
      "spent",
      "investment",
      "errors",
      "answers",
      "correct",
    ].every((k) => integer(v[k]))
  )
    return false;
  if (
    !v.stock ||
    !Object.keys(names).every((k) => integer(v.stock[k])) ||
    Object.keys(v.stock).length !== Object.keys(names).length
  )
    return false;
  const project = v.wing === null ? null : projects[v.wing];
  if (
    v.coins !== startingCoins + v.earned - v.spent - v.investment ||
    v.correct > v.answers ||
    v.investment !== (project?.cost ?? 0)
  )
    return false;
  if (!Array.isArray(v.beds) || v.beds.length !== (v.wing === "botany" ? 3 : 2))
    return false;
  if (
    !v.beds.every(
      (b) =>
        b === null ||
        (b &&
          Object.hasOwn(crops, b.type) &&
          Number.isFinite(b.t) &&
          b.t >= 0 &&
          b.t <= crops[b.type].duration &&
          typeof b.watered === "boolean" &&
          (b.boost === null || Object.hasOwn(speed, b.boost))),
    )
  )
    return false;
  return (
    Array.isArray(v.queue) &&
    v.queue.every((k) => Object.hasOwn(offers, k)) &&
    Array.isArray(v.orders) &&
    v.orders.every((k) => Object.hasOwn(recipes, k)) &&
    (!project || project.contracts.every((k) => v.orders.includes(k))) &&
    Array.isArray(v.logs) &&
    v.logs.length > 0 &&
    v.logs.every((l) => typeof l === "string") &&
    (data.checked === null ||
      (data.checked === data.recipe && Boolean(recipes[data.recipe].choices)))
  );
}
function restoreSession() {
  let stored;
  try {
    stored = localStorage.getItem(saveKey);
  } catch {
    saveStatus(
      "Локальное сохранение в этом браузере недоступно. Можно играть и печатать отчёт.",
    );
    return;
  }
  if (stored === null) return;
  try {
    const data = JSON.parse(stored);
    if (!isValidSave(data)) throw new Error();
    s = data.session;
    zone = data.zone;
    recipe = data.recipe;
    checked = data.checked;
    saveStatus("Смена восстановлена с последнего сохранённого хода.");
  } catch {
    saveStatus("Сохранение не прочитано. Открыта новая смена.");
  }
}
restoreSession();
render();
