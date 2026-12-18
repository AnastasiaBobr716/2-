const exerciseList = document.querySelector("[data-exercise-list]");

function updateExerciseProgress() {
  if (!exerciseList) return;

  const exercises = [...exerciseList.querySelectorAll(".exercise-card")];
  const completed = exercises.filter((exercise) => exercise.classList.contains("is-done")).length;
  const total = exercises.length;
  const percent = total ? Math.round((completed / total) * 100) : 0;

  document.querySelector("[data-completed-count]").textContent = completed;
  document.querySelector("[data-total-count]").textContent = total;
  document.querySelector("[data-completion-percent]").textContent = `${percent}%`;
  document.querySelector("[data-progress-label]").textContent = `${completed}/${total} выполнено`;
  document.querySelector(".completion-ring").setAttribute("aria-label", `${percent} процентов готово`);
  document.querySelector("#completion-title").textContent = completed === total && total > 0
    ? "Тренировка завершена"
    : "План на сегодня";
}

exerciseList?.addEventListener("click", (event) => {
  const button = event.target.closest("button[aria-pressed]");
  if (!button) return;

  const exercise = button.closest(".exercise-card");
  const isDone = button.getAttribute("aria-pressed") !== "true";
  button.setAttribute("aria-pressed", String(isDone));
  exercise.classList.toggle("is-done", isDone);
  button.innerHTML = isDone ? "<span aria-hidden=\"true\">✓</span> Готово" : "Отметить";
  updateExerciseProgress();
});

const exerciseDialog = document.querySelector("[data-exercise-dialog]");
document.querySelector("[data-open-dialog]")?.addEventListener("click", () => exerciseDialog.showModal());

document.querySelector("[data-add-exercise]")?.addEventListener("submit", (event) => {
  event.preventDefault();
  const form = event.currentTarget;
  const name = form.elements.name.value.trim();
  const details = form.elements.details.value.trim() || "Добавлено в план на сегодня";
  const item = document.createElement("li");
  item.className = "exercise-card";
  item.innerHTML = `
    <span class="exercise-number">${String(exerciseList.children.length + 1).padStart(2, "0")}</span>
    <span class="exercise-icon" aria-hidden="true">＋</span>
    <span class="exercise-info"><strong></strong><small></small></span>
    <button class="button button-done" type="button" aria-pressed="false">Отметить</button>
  `;
  item.querySelector(".exercise-info strong").textContent = name;
  item.querySelector(".exercise-info small").textContent = details;
  exerciseList.append(item);
  form.reset();
  exerciseDialog.close();
  updateExerciseProgress();
});

const profileForm = document.querySelector("[data-profile-form]");
const editButton = document.querySelector("[data-edit-profile]");

if (profileForm && editButton) {
  const savedProfile = JSON.parse(localStorage.getItem("repit-profile") || "null");
  if (savedProfile) {
    for (const [field, value] of Object.entries(savedProfile)) {
      if (profileForm.elements[field]) profileForm.elements[field].value = value;
    }
    document.querySelector("[data-profile-name]").textContent = savedProfile.name;
  }

  editButton.addEventListener("click", () => {
    profileForm.querySelectorAll("input, select").forEach((field) => { field.disabled = false; });
    profileForm.querySelector("[data-profile-message]").textContent = "";
    profileForm.querySelector(".profile-save").hidden = false;
    editButton.hidden = true;
    profileForm.elements.name.focus();
  });

  profileForm.addEventListener("submit", (event) => {
    event.preventDefault();
    const profile = Object.fromEntries(new FormData(profileForm));
    localStorage.setItem("repit-profile", JSON.stringify(profile));
    document.querySelector("[data-profile-name]").textContent = profile.name;
    profileForm.querySelectorAll("input, select").forEach((field) => { field.disabled = true; });
    profileForm.querySelector(".profile-save").hidden = true;
    editButton.hidden = false;
    profileForm.querySelector("[data-profile-message]").textContent = "Изменения сохранены.";
  });
}

updateExerciseProgress();
