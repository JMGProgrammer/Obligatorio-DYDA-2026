import React, { useCallback, useEffect, useState } from 'react';
import {
  ActivityIndicator,
  FlatList,
  RefreshControl,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import { useNavigation } from '@react-navigation/native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { ArticuloCard } from '../components/ArticuloCard';
import { articuloService } from '../services/articuloService';
import { ArticuloReadDTO } from '../types';

export default function NoticiasScreen() {
  const navigation = useNavigation<any>();
  const [articulos, setArticulos] = useState<ArticuloReadDTO[]>([]);
  const [cargando, setCargando] = useState(true);
  const [refrescando, setRefrescando] = useState(false);
  const [error, setError] = useState(false);

  const cargar = useCallback(async (refresh = false) => {
    if (refresh) {
      setRefrescando(true);
    } else {
      setCargando(true);
    }
    setError(false);
    try {
      const datos = await articuloService.listarPublicados();
      setArticulos(
        [...datos].sort((a, b) =>
          new Date(b.fechaPublicacion ?? 0).getTime() -
          new Date(a.fechaPublicacion ?? 0).getTime()
        )
      );
    } catch {
      setError(true);
    } finally {
      setCargando(false);
      setRefrescando(false);
    }
  }, []);

  useEffect(() => {
    const init = async () => {
      await cargar();
    };
    void init();
  }, [cargar]);

  if (cargando) {
    return <View style={styles.centrado}><ActivityIndicator size="large" color="#2563eb" /></View>;
  }

  return (
    <SafeAreaView style={styles.container} edges={['top']}>
      <View style={styles.header}>
        <Text style={styles.titulo}>Crónicas</Text>
      </View>
      {error ? (
        <View style={styles.centrado}>
          <Text style={styles.error}>No se pudieron cargar las crónicas.</Text>
          <TouchableOpacity onPress={() => cargar()}><Text style={styles.reintentar}>Reintentar</Text></TouchableOpacity>
        </View>
      ) : (
        <FlatList
          data={articulos}
          keyExtractor={(item) => String(item.id)}
          renderItem={({ item }) => (
            <ArticuloCard articulo={item} onPress={() => navigation.navigate('ArticuloDetalle', { slug: item.slug })} />
          )}
          refreshControl={<RefreshControl refreshing={refrescando} onRefresh={() => cargar(true)} />}
          contentContainerStyle={styles.lista}
          ListEmptyComponent={<Text style={styles.vacio}>No hay crónicas publicadas.</Text>}
        />
      )}
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: '#f8fafc', paddingTop: 24 },
  header: { alignItems: 'center', paddingHorizontal: 16, paddingBottom: 12 },
  titulo: { color: '#0f172a', fontSize: 30, lineHeight: 38, fontWeight: '800' },
  lista: { paddingBottom: 24 },
  centrado: { flex: 1, justifyContent: 'center', alignItems: 'center', padding: 24 },
  error: { color: '#475569', marginBottom: 12 },
  reintentar: { color: '#2563eb', fontWeight: '700' },
  vacio: { textAlign: 'center', color: '#64748b', marginTop: 32 },
});
