window.theme = {
  get: function () {
    return localStorage.getItem("theme") || "light";
  },
  set: function (value) {
    localStorage.setItem("theme", value);
    document.documentElement.setAttribute("data-theme", value);
  },
  applySaved: function () {
    const value = localStorage.getItem("theme") || "light";
    document.documentElement.setAttribute("data-theme", value);
    return value;
  }
};

