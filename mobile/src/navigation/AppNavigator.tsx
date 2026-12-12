import React from 'react';
import { NavigationContainer } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import { createBottomTabNavigator } from '@react-navigation/bottom-tabs';
import { View, ActivityIndicator } from 'react-native';
import { Ionicons } from '@expo/vector-icons';
import { useAuth } from '../context/AuthContext';
import LoginScreen from '../screens/LoginScreen';
import RegistroScreen from '../screens/RegistroScreen';
import HomeScreen from '../screens/HomeScreen';
import ArticuloDetalleScreen from '../screens/ArticuloDetalleScreen';
import PerfilScreen from '../screens/PerfilScreen';
import NoticiasScreen from '../screens/NoticiasScreen';
import PartidoDetalleScreen from '../screens/PartidoDetalleScreen';
import TorneosScreen from '../screens/TorneosScreen';
import TorneoDetalleScreen from '../screens/TorneoDetalleScreen';
import ErrorScreen from '../screens/ErrorScreen';
import NotFoundScreen from '../screens/NotFoundScreen';
import { RootStackParamList } from '../types';

const Stack = createNativeStackNavigator<RootStackParamList>();
const Tab = createBottomTabNavigator();

function PantallasPublicas() {
  return (
    <Stack.Navigator screenOptions={{ headerShown: false }}>
      <Stack.Screen name="Login" component={LoginScreen} />
      <Stack.Screen name="Registro" component={RegistroScreen} />
    </Stack.Navigator>
  );
}

function PantallasPrivadas() {
  return (
    <Tab.Navigator
      screenOptions={({ route }) => ({
        tabBarIcon: ({ focused, color, size }) => {
          const nombre = route.name === 'Home' ? 'home' : route.name === 'Noticias' ? 'newspaper' : route.name === 'Torneos' ? 'trophy' : 'person';
          return (
            <Ionicons
              name={`${nombre}${focused ? '' : '-outline'}` as keyof typeof Ionicons.glyphMap}
              size={size}
              color={color}
            />
          );
        },
        tabBarActiveTintColor: '#2563eb',
        tabBarInactiveTintColor: '#94a3b8',
        headerShown: false,
      })}
    >
      <Tab.Screen name="Home" component={HomeScreen} />
      <Tab.Screen name="Noticias" component={NoticiasScreen} />
      <Tab.Screen name="Torneos" component={TorneosScreen} />
      <Tab.Screen name="Perfil" component={PerfilScreen} />
    </Tab.Navigator>
  );
}

export default function AppNavigator() {
  const { state } = useAuth();

  if (state.isLoading) {
    return (
      <View style={styles.contenedorCarga}>
        <ActivityIndicator size="large" color="#2563eb" />
      </View>
    );
  }

  return (
    <NavigationContainer>
      <Stack.Navigator screenOptions={{ headerShown: false }}>
        {!state.isAuthenticated ? (
          <Stack.Screen name="Auth" component={PantallasPublicas} />
        ) : (
          <>
            <Stack.Screen name="Main" component={PantallasPrivadas} />
            <Stack.Screen name="ArticuloDetalle" component={ArticuloDetalleScreen} />
            <Stack.Screen name="PartidoDetalle" component={PartidoDetalleScreen} />
            <Stack.Screen name="TorneoDetalle" component={TorneoDetalleScreen} />
            <Stack.Screen name="Error" component={ErrorScreen} />
            <Stack.Screen name="NotFound" component={NotFoundScreen} />
          </>
        )}
      </Stack.Navigator>
    </NavigationContainer>
  );
}

const styles = {
  contenedorCarga: {
    flex: 1,
    justifyContent: 'center' as const,
    alignItems: 'center' as const,
  },
};
