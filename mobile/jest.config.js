module.exports = {
  preset: 'jest-expo',
  transformIgnorePatterns: [
    'node_modules/(?!(jest-)?react-native|react-native|@react-native|@react-navigation|expo|@expo)',
  ],
  moduleNameMapper: {
    '^react-native$': 'react-native',
    '^react-native/Libraries/AppState/useAppState$': '<rootDir>/node_modules/react-native/Libraries/AppState/AppState.js',
  },
};
