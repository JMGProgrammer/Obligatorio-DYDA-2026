import React from 'react';
import { NavigationContainer } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import { createBottomTabNavigator } from '@react-navigation/bottom-tabs';
import {
  View,
  Text,
  StyleSheet,
  ActivityIndicator,
} from 'react-native';
import { useAuth } from '../context/AuthContext';
import LoginScreen from '../screens/LoginScreen';
import RegistroScreen from '../screens/RegistroScreen';
import HomeScreen from '../screens/HomeScreen';
import ArticuloDetalleScreen from '../screens/ArticuloDetalleScreen';
import PerfilScreen from '../screens/PerfilScreen';
import { RootStackParamList } from '../types';

const Stack = createNativeStackNavigator<RootStackParamList>();
const Tab = createBottomTabNavigator();

function PantallasPúblicas() {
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
          let nombreIcono = '';
          if (route.name === 'Home') {
            nombreIcono = 'inicio';
          } else if (route.name === 'Perfil') {
            nombreIcono = 'perfil';
          }
          return (
            <View style={styles.iconoContenedor}>
              <Text style={[
                styles.iconoTexto,
                { color: focused ? '#2563eb' : '#94a3b8' },
              ]}>
                {nombreIcono === 'inicio' ? '🏠' : '👤'}
              </Text>
            </View>
          );
        },
        tabBarActiveTintColor: '#2563eb',
        tabBarInactiveTintColor: '#94a3b8',
        headerShown: false,
      })}
    >
      <Tab.Screen name="Home" component={HomeScreen} />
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
          <Stack.Screen name="Auth" component={PantallasPúblicas} />
        ) : (
          <>
            <Stack.Screen name="Main" component={PantallasPrivadas} />
            <Stack.Screen
              name="ArticuloDetalle"
              component={ArticuloDetalleScreen}
            />
          </>
        )}
      </Stack.Navigator>
    </NavigationContainer>
  );
}

const styles = StyleSheet.create({
  contenedorCarga: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
  },
  iconoContenedor: {
    alignItems: 'center',
  },
  iconoTexto: {
    fontSize: 24,
  },
});
