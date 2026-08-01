/* jshint esversion: 11 */
'use strict';

// =========================================================
// Clock
// =========================================================

const clockEl = document.getElementById('clock');
const msEl = document.getElementById('milliseconds');

function updateClock() {
  const now = new Date();
  const h = String(now.getHours()).padStart(2, '0');
  const m = String(now.getMinutes()).padStart(2, '0');
  const s = String(now.getSeconds()).padStart(2, '0');
  const ms = String(now.getMilliseconds()).padStart(3, '0');
  clockEl.textContent = `${h}:${m}:${s}`;
  msEl.textContent = `.${ms}`;
}

// Update clock via requestAnimationFrame for smooth millisecond display
function clockLoop() {
  updateClock();
  requestAnimationFrame(clockLoop);
}

clockLoop();

// =========================================================
// Frame Rate Measurement
// =========================================================

const fpsSelectorEl = document.getElementById('fps-selector');
const measuredFpsEl = document.getElementById('measured-fps');
const frameCounterEl = document.getElementById('frame-counter');
const droppedFramesEl = document.getElementById('dropped-frames');

let frameCount = 0;
let droppedFrames = 0;
let lastFrameTime = performance.now();
let frameTimes = [];
let lastFpsUpdate = performance.now();
let totalExpectedFrames = 0;
let measurementStart = performance.now();

function measureFrames(timestamp) {
  const delta = timestamp - lastFrameTime;
  lastFrameTime = timestamp;

  frameCount++;
  frameCounterEl.textContent = frameCount;

  // Track recent frame intervals for measured FPS calculation
  frameTimes.push(delta);
  if (frameTimes.length > 60) {
    frameTimes.shift();
  }

  // Detect dropped frames relative to the selected target FPS
  const targetFps = parseInt(fpsSelectorEl.value, 10);
  const targetInterval = 1000 / targetFps;

  // Count a drop if the frame took more than 1.5× the target interval
  if (delta > targetInterval * 1.5) {
    const missedFrames = Math.round(delta / targetInterval) - 1;
    if (missedFrames > 0) {
      droppedFrames += missedFrames;
      droppedFramesEl.textContent = droppedFrames;
    }
  }

  // Update measured FPS every second
  const elapsed = timestamp - lastFpsUpdate;
  if (elapsed >= 1000) {
    if (frameTimes.length > 0) {
      const avgInterval = frameTimes.reduce((a, b) => a + b, 0) / frameTimes.length;
      const measuredFps = Math.round(1000 / avgInterval);
      measuredFpsEl.textContent = measuredFps;
    }
    lastFpsUpdate = timestamp;
  }

  requestAnimationFrame(measureFrames);
}

requestAnimationFrame(measureFrames);

// Reset counters when target FPS changes
fpsSelectorEl.addEventListener('change', () => {
  frameCount = 0;
  droppedFrames = 0;
  frameTimes = [];
  frameCounterEl.textContent = 0;
  droppedFramesEl.textContent = 0;
  measuredFpsEl.textContent = '--';
  measurementStart = performance.now();
});

// =========================================================
// Video Player
// =========================================================

const videoPlayer = document.getElementById('video-player');
const fileInput = document.getElementById('video-file-input');
const filenameEl = document.getElementById('video-filename');
const timecodeEl = document.getElementById('video-timecode');

// Convert seconds to SMPTE-style timecode HH:MM:SS:FF
function toTimecode(seconds, fps) {
  const totalSeconds = Math.floor(seconds);
  const h = Math.floor(totalSeconds / 3600);
  const m = Math.floor((totalSeconds % 3600) / 60);
  const s = totalSeconds % 60;
  const frames = Math.floor((seconds - totalSeconds) * fps);
  return [
    String(h).padStart(2, '0'),
    String(m).padStart(2, '0'),
    String(s).padStart(2, '0'),
    String(frames).padStart(2, '0')
  ].join(':');
}

function updateTimecode() {
  const fps = parseInt(fpsSelectorEl.value, 10);
  timecodeEl.textContent = toTimecode(videoPlayer.currentTime, fps);
}

videoPlayer.addEventListener('timeupdate', updateTimecode);

// Load a video file from disk
fileInput.addEventListener('change', (event) => {
  const file = event.target.files[0];
  if (!file) return;

  const rawUrl = URL.createObjectURL(file);

  // Parse the URL and verify it is a blob: URL before using it.
  // URL.createObjectURL always returns a blob: URL, but parsing it through
  // the URL constructor sanitises the value and makes the intent explicit.
  let safeUrl;
  try {
    const parsed = new URL(rawUrl);
    if (parsed.protocol !== 'blob:') {
      URL.revokeObjectURL(rawUrl);
      return;
    }
    safeUrl = parsed.href;
  } catch (_) {
    URL.revokeObjectURL(rawUrl);
    return;
  }

  // Revoke the previous object URL to free memory
  if (videoPlayer.src && videoPlayer.src.startsWith('blob:')) {
    URL.revokeObjectURL(videoPlayer.src);
  }

  videoPlayer.src = safeUrl;
  videoPlayer.load();
  filenameEl.textContent = file.name;
  timecodeEl.textContent = '00:00:00:00';
});

// Allow keyboard activation of the file label
document.querySelector('.file-label').addEventListener('keydown', (e) => {
  if (e.key === 'Enter' || e.key === ' ') {
    e.preventDefault();
    fileInput.click();
  }
});
