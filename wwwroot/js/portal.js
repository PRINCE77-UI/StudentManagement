(() => {
  'use strict';

  const API = '/api/students';

  const $ = (id) => document.getElementById(id);
  const els = {
    form: $('student-form'),
    title: $('form-title'),
    errors: $('form-errors'),
    name: $('name'),
    email: $('email'),
    course: $('course'),
    age: $('age'),
    submit: $('submit-btn'),
    reset: $('reset-btn'),
    search: $('search'),
    rows: $('student-rows'),
    empty: $('empty-state'),
    count: $('count-label'),
    toast: $('toast')
  };

  const state = { students: [], editingId: null, query: '' };
  let toastTimer;

  /* ---------- API helper ---------- */
  async function request(url, options = {}) {
    const res = await fetch(url, {
      headers: { 'Content-Type': 'application/json' },
      ...options
    });

    if (res.status === 204) return null;

    const data = await res.json().catch(() => null);
    if (!res.ok) throw new ApiError(errorMessages(data, res.status));
    return data;
  }

  class ApiError extends Error {
    constructor(messages) {
      super(messages[0]);
      this.messages = messages;
    }
  }

  function errorMessages(data, status) {
    if (data && data.errors) return Object.values(data.errors).flat();
    if (data && data.detail) return [data.detail];
    if (data && data.title) return [data.title];
    return [`Request failed (status ${status}).`];
  }

  /* ---------- Rendering ---------- */
  function visibleStudents() {
    const q = state.query.trim().toLowerCase();
    if (!q) return state.students;
    return state.students.filter((s) =>
      [s.name, s.email, s.course].some((v) => v.toLowerCase().includes(q)));
  }

  function cell(text, className) {
    const td = document.createElement('td');
    td.textContent = text;
    if (className) td.className = className;
    return td;
  }

  function actionButton(label, action, id, extraClass) {
    const btn = document.createElement('button');
    btn.type = 'button';
    btn.className = `btn btn--small ${extraClass}`;
    btn.textContent = label;
    btn.dataset.action = action;
    btn.dataset.id = id;
    return btn;
  }

  function render() {
    const list = visibleStudents();

    const rows = list.map((s) => {
      const tr = document.createElement('tr');
      if (s.id === state.editingId) tr.classList.add('is-editing');

      const actions = document.createElement('td');
      actions.className = 'actions';
      actions.append(
        actionButton('Edit', 'edit', s.id, 'btn--ghost'),
        actionButton('Delete', 'delete', s.id, 'btn--danger')
      );

      tr.append(
        cell(s.id, 'id'),
        cell(s.name, 'name'),
        cell(s.email),
        cell(s.course),
        cell(s.age, 'num'),
        actions
      );
      return tr;
    });

    els.rows.replaceChildren(...rows);

    if (list.length === 0) {
      els.empty.hidden = false;
      els.empty.textContent = state.students.length === 0
        ? 'No students yet. Use the form to add the first record.'
        : 'No students match your search.';
    } else {
      els.empty.hidden = true;
    }

    els.count.textContent = `Showing ${list.length} of ${state.students.length} students`;
  }

  function showErrors(messages) {
    els.errors.replaceChildren();
    if (!messages || messages.length === 0) {
      els.errors.hidden = true;
      return;
    }
    const ul = document.createElement('ul');
    messages.forEach((m) => {
      const li = document.createElement('li');
      li.textContent = m;
      ul.append(li);
    });
    els.errors.append(ul);
    els.errors.hidden = false;
  }

  function toast(message, type) {
    clearTimeout(toastTimer);
    els.toast.textContent = message;
    els.toast.className = `toast ${type === 'error' ? 'is-error' : 'is-ok'}`;
    els.toast.hidden = false;
    toastTimer = setTimeout(() => { els.toast.hidden = true; }, 3200);
  }

  /* ---------- Form state ---------- */
  function resetForm() {
    state.editingId = null;
    els.form.reset();
    els.title.textContent = 'Add student';
    els.submit.textContent = 'Add student';
    els.reset.textContent = 'Clear form';
    showErrors([]);
    render();
  }

  function startEdit(student) {
    state.editingId = student.id;
    els.name.value = student.name;
    els.email.value = student.email;
    els.course.value = student.course;
    els.age.value = student.age;
    els.title.textContent = `Edit student #${student.id}`;
    els.submit.textContent = 'Save changes';
    els.reset.textContent = 'Cancel edit';
    showErrors([]);
    render();
    els.name.focus();
  }

  function clientValidation() {
    const problems = [];
    if (els.name.value.trim().length < 2) problems.push('Student name must be at least 2 characters.');
    if (!els.email.validity.valid || !els.email.value.trim()) problems.push('Enter a valid email address.');
    if (!els.course.value) problems.push('Select a course.');
    const age = Number(els.age.value);
    if (!Number.isInteger(age) || age < 16 || age > 60) problems.push('Age must be between 16 and 60.');
    return problems;
  }

  /* ---------- Actions ---------- */
  async function loadStudents() {
    try {
      state.students = await request(API);
      render();
    } catch (err) {
      els.count.textContent = 'Could not load students';
      toast(err.message, 'error');
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();

    const problems = clientValidation();
    if (problems.length) {
      showErrors(problems);
      return;
    }

    const payload = {
      name: els.name.value.trim(),
      email: els.email.value.trim(),
      course: els.course.value,
      age: Number(els.age.value)
    };

    const editing = state.editingId !== null;
    els.submit.disabled = true;

    try {
      await request(editing ? `${API}/${state.editingId}` : API, {
        method: editing ? 'PUT' : 'POST',
        body: JSON.stringify(payload)
      });
      toast(editing ? 'Student updated' : 'Student added', 'ok');
      resetForm();
      await loadStudents();
    } catch (err) {
      showErrors(err.messages || [err.message]);
    } finally {
      els.submit.disabled = false;
    }
  }

  async function handleRowClick(event) {
    const btn = event.target.closest('button[data-action]');
    if (!btn) return;

    const id = Number(btn.dataset.id);
    const student = state.students.find((s) => s.id === id);
    if (!student) return;

    if (btn.dataset.action === 'edit') {
      startEdit(student);
      return;
    }

    if (!window.confirm(`Delete ${student.name}? This cannot be undone.`)) return;

    try {
      await request(`${API}/${id}`, { method: 'DELETE' });
      toast('Student deleted', 'ok');
      if (state.editingId === id) resetForm();
      await loadStudents();
    } catch (err) {
      toast(err.message, 'error');
    }
  }

  /* ---------- Wiring ---------- */
  els.form.addEventListener('submit', handleSubmit);
  els.reset.addEventListener('click', resetForm);
  els.rows.addEventListener('click', handleRowClick);
  els.search.addEventListener('input', () => {
    state.query = els.search.value;
    render();
  });

  loadStudents();
})();
