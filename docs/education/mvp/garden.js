// Isometric illustration of the two work areas. Coordinates are in workshop tiles.
function paintGarden(beds, zone, wing) {
  const canvas = document.querySelector("#garden"),
    c = canvas.getContext("2d");
  const project = ([x, y, z = 0]) => [
    294 + (x - y) * 35,
    117 + (x + y) * 14 - z * 29,
  ];
  function polygon(points, fill, stroke, weight = 1) {
    c.beginPath();
    points
      .map(project)
      .forEach(([x, y], i) => (i ? c.lineTo(x, y) : c.moveTo(x, y)));
    c.closePath();
    if (fill) {
      c.fillStyle = fill;
      c.fill();
    }
    if (stroke) {
      c.lineWidth = weight;
      c.strokeStyle = stroke;
      c.stroke();
    }
  }
  function line(a, b, color, w = 1) {
    const [x, y] = project(a),
      [u, v] = project(b);
    c.beginPath();
    c.moveTo(x, y);
    c.lineTo(u, v);
    c.lineWidth = w;
    c.strokeStyle = color;
    c.stroke();
  }
  function box(x, y, z, w, d, h, top, left, right) {
    polygon(
      [
        [x, y, z + h],
        [x + w, y, z + h],
        [x + w, y + d, z + h],
        [x, y + d, z + h],
      ],
      top,
    );
    polygon(
      [
        [x, y + d, z],
        [x + w, y + d, z],
        [x + w, y + d, z + h],
        [x, y + d, z + h],
      ],
      left,
    );
    polygon(
      [
        [x + w, y, z],
        [x + w, y + d, z],
        [x + w, y + d, z + h],
        [x + w, y, z + h],
      ],
      right,
    );
  }
  function leaf(x, y, z, scale, tone) {
    const [px, py] = project([x, y, z]);
    c.save();
    c.translate(px, py);
    c.scale(scale, scale);
    for (let i = 0; i < 5; i++) {
      let s = i % 2 ? -1 : 1;
      c.fillStyle = i % 2 ? tone : "#9eb373";
      c.beginPath();
      c.moveTo(0, -i * 3);
      c.bezierCurveTo(
        s * 15,
        -8 - i * 3,
        s * 11,
        -16 - i * 3,
        s * 4,
        -11 - i * 3,
      );
      c.quadraticCurveTo(0, -8 - i * 3, 0, -i * 3);
      c.fill();
    }
    c.restore();
  }
  c.clearRect(0, 0, 760, 340);
  for (let i = -6; i <= 13; i++) {
    line([i, -6], [i, 11], "#225343");
    line([-5, i], [15, i], "#225343");
  }
  box(-1, 0, -0.35, 10, 5, 0.35, "#9d9975", "#717453", "#586449");
  box(-0.7, 0.2, 0, 5.9, 4.6, 0.12, "#c1c29b", "#888d6e", "#8e9472");
  for (let i = 0; i < 5; i++) {
    line([i, 0.25, 0.12], [i, 4.7, 0.12], "#a3a786");
  }
  for (const y of [0.3, 4.65])
    for (const x of [-0.6, 1.3, 3.2, 5.1]) {
      line([x, y, 0.15], [x, y, 2.8], "#c7d2af", 2);
      line([x, y, 2.8], [x, 2.5, 4.15], "#d3ddbf", 2);
    }
  for (const [y, z] of [
    [0.3, 2.8],
    [2.5, 4.15],
    [4.65, 2.8],
  ])
    line([-0.6, y, z], [5.1, y, z], "#d2d7b9", 3);
  for (let b = 0; b < beds.length; b++) {
    const y = 0.7 + (beds.length === 3 ? 1.4 : 2.45) * b;
    box(-0.28, y, 0.15, 4.95, 1.05, 0.37, "#66543e", "#9d714d", "#795a3e");
    if (beds[b])
      for (let i = 0; i < 9; i++)
        leaf(
          -0.02 + i * 0.53,
          y + 0.5,
          0.53,
          beds[b].watered ? 1.24 : 0.9,
          b ? "#6a9770" : "#618e4c",
        );
  }
  polygon(
    [
      [-0.6, 0.3, 2.8],
      [5.1, 0.3, 2.8],
      [5.1, 2.5, 4.15],
      [-0.6, 2.5, 4.15],
    ],
    "rgba(180,224,197,.22)",
  );
  polygon(
    [
      [-0.6, 2.5, 4.15],
      [5.1, 2.5, 4.15],
      [5.1, 4.65, 2.8],
      [-0.6, 4.65, 2.8],
    ],
    "rgba(200,236,215,.13)",
  );
  for (const x of [-0.6, 1.3, 3.2, 5.1]) {
    line([x, 4.65, 0.12], [x, 4.65, 2.8], "#d9d7b3", 2.7);
    line([x, 4.65, 2.8], [x, 2.5, 4.15], "#d9d7b3", 2.7);
  }
  for (const x of [6, 8.45])
    for (const y of [0.6, 2.1])
      box(x, y, 0.01, 0.13, 0.13, 1.1, "#9f9673", "#635740", "#7a7257");
  box(5.8, 0.35, 1.1, 3.15, 2, 0.15, "#e0c39b", "#a68c69", "#b49d75");
  for (const [x, y, col] of [
    [6.3, 1.5, "#74afab"],
    [7.1, 0.85, "#ce9c64"],
    [8.1, 1.3, "#a2bc92"],
  ]) {
    box(x, y, 1.26, 0.33, 0.34, 0.48, col, col, "#547c72");
    box(
      x + 0.05,
      y + 0.04,
      1.74,
      0.23,
      0.25,
      0.15,
      "#edddae",
      "#aea283",
      "#b4ac88",
    );
  }
  box(6.25, 3, -0.01, 1.05, 0.8, 0.55, "#cbac77", "#a58959", "#977b4e");

  if (wing === "botany") {
    // A public flower walk extends from the glasshouse.
    box(-1, 5, 0, 6, 1.3, 0.24, "#b09f85", "#6c8161", "#6a7762");
    for (let i = 0; i < 9; i++) {
      const x = -0.6 + i * 0.6;
      leaf(x, 5.6, 0.24, 1.1, "#5ba36c");
      for (let j = 0; j < 3; j++) {
        const [u, v] = project([x + 0.12 * j, 5.6, 0.88 + j * 0.12]);
        c.fillStyle = j % 2 ? "#ffbb7a" : "#eb94b3";
        c.beginPath();
        c.arc(u, v, 4, 0, Math.PI * 2);
        c.fill();
      }
    }
  } else if (wing === "analysis") {
    // The analytical wing adds a separate glass instrument pavilion.
    box(6, -2.8, 0, 3.8, 2.4, 0.28, "#97b3af", "#587b79", "#496969");
    box(6.2, -2.6, 0.28, 3.4, 2, 1.9, "#b7d8d1", "#6eaca9", "#52989a");
    for (const x of [6.2, 7.3, 8.5, 9.6])
      line([x, -0.6, 0.28], [x, -0.6, 2.18], "#d4e5cf", 3);
    box(6.1, -2.7, 2.18, 3.6, 2.2, 0.19, "#e8c996", "#bb9a70", "#9c926f");
    box(7.5, -2.1, 2.38, 0.8, 0.8, 0.5, "#f2e3b4", "#e5b878", "#bba481");
  }
  const points = {
    orders: [5.6, 4.7, 0.3],
    field: [1.6, 2.6, 3.8],
    lab: [7.6, 1.4, 2.3],
    supply: [6.75, 3.4, 1.0],
  };
  const [u, v] = project(points[zone]);
  c.fillStyle = "#f5d477";
  c.strokeStyle = "#493623";
  c.lineWidth = 2;
  c.beginPath();
  c.moveTo(u, v);
  c.lineTo(u - 10, v - 18);
  c.arc(u, v - 19, 10, Math.PI, 0);
  c.lineTo(u, v);
  c.fill();
  c.stroke();
  c.fillStyle = "#254939";
  c.beginPath();
  c.arc(u, v - 19, 3.4, 0, Math.PI * 2);
  c.fill();
}
