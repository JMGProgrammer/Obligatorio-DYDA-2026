import React from 'react';
import { View, Text, Image, TouchableOpacity, StyleSheet } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { useNavigation } from '@react-navigation/native';

export type ErrorScreenParams = {
  mensaje?: string;
  titulo?: string;
  onReintentar?: () => void;
};

export default function ErrorScreen({ route }: any) {
  const navigation = useNavigation<any>();
  const { mensaje = 'Ocurrió un error inesperado.', titulo = 'Error' } = route.params ?? {};

  return (
    <SafeAreaView style={styles.container} edges={['top']}>
      <View style={styles.card}>
        <Image
          source={require('../../assets/reporteros-app-web.png')}
          style={styles.logo}
          resizeMode="contain"
        />
        <Text style={styles.titulo}>{titulo}</Text>
        <Text style={styles.mensaje}>{mensaje}</Text>
        <View style={styles.actions}>
          <TouchableOpacity style={styles.botonPrimario} onPress={() => navigation.reset({ index: 0, routes: [{ name: 'Home' }] })}>
            <Text style={styles.botonTexto}>Volver al inicio</Text>
          </TouchableOpacity>
          {route.params?.onReintentar ? (
            <TouchableOpacity style={styles.botonSecundario} onPress={route.params.onReintentar}>
              <Text style={styles.botonTextoSecundario}>Reintentar</Text>
            </TouchableOpacity>
          ) : null}
        </View>
      </View>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f8fafc',
    justifyContent: 'center',
    alignItems: 'center',
    padding: 24,
  },
  card: {
    width: '100%',
    maxWidth: 320,
    alignItems: 'center',
  },
  logo: {
    width: 80,
    height: 80,
    marginBottom: 20,
  },
  titulo: {
    fontSize: 24,
    fontWeight: '800',
    color: '#0f172a',
    textAlign: 'center',
    marginBottom: 12,
  },
  mensaje: {
    fontSize: 15,
    color: '#64748b',
    textAlign: 'center',
    marginBottom: 24,
    lineHeight: 22,
  },
  actions: {
    gap: 12,
  },
  botonPrimario: {
    backgroundColor: '#2563eb',
    borderRadius: 8,
    padding: 14,
    alignItems: 'center',
    width: '100%',
  },
  botonTexto: {
    color: '#fff',
    fontSize: 16,
    fontWeight: '600',
  },
  botonSecundario: {
    backgroundColor: '#fff',
    borderWidth: 1,
    borderColor: '#e2e8f0',
    borderRadius: 8,
    padding: 14,
    alignItems: 'center',
    width: '100%',
  },
  botonTextoSecundario: {
    color: '#2563eb',
    fontSize: 16,
    fontWeight: '600',
  },
});
