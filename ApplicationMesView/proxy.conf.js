// Dev-server proxy for the Angular app.
//
// Default target: the API launched from Visual Studio with the "IIS Express"
// profile, which listens on https://localhost:44303 (self-signed dev cert).
//
// Override the target without editing this file:
//   $env:MES_API_URL = 'http://localhost:5017'; npm start
//
// (`dotnet run --launch-profile http` serves the API on http://localhost:5017.)

const target = process.env.MES_API_URL || 'https://localhost:44303';

module.exports = {
  '/api': {
    target,
    secure: false,
    changeOrigin: true,
    logLevel: 'warn'
  }
};
