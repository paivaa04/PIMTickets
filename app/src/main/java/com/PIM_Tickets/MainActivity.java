package com.PIM_Tickets;

import android.content.Intent;
import android.os.Bundle;

import androidx.appcompat.app.AppCompatActivity;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import com.google.android.material.floatingactionbutton.FloatingActionButton;
import com.google.firebase.firestore.FirebaseFirestore;

public class MainActivity extends AppCompatActivity {

    private RecyclerView recyclerViewChamados;
    private FloatingActionButton fabAdicionarChamado;
    private FirebaseFirestore db;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);

        db = FirebaseFirestore.getInstance();
        recyclerViewChamados = findViewById(R.id.recyclerViewChamados);
        fabAdicionarChamado = findViewById(R.id.fabAdicionarChamado);

        recyclerViewChamados.setLayoutManager(new LinearLayoutManager(this));

        fabAdicionarChamado.setOnClickListener(v -> {
            startActivity(new Intent(MainActivity.this, NovoChamadoActivity.class));
        });

        // Futuramente, aqui carregaremos os dados do Firestore
    }
}
