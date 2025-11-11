package com.PIM_Tickets;

import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.google.firebase.firestore.FirebaseFirestore;

import java.util.HashMap;
import java.util.Map;

public class NovoChamadoActivity extends AppCompatActivity {

    private EditText editTitulo, editDescricao;
    private Button btnSalvar;
    private FirebaseFirestore db;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_novo_chamado);

        db = FirebaseFirestore.getInstance();
        editTitulo = findViewById(R.id.editTituloChamado);
        editDescricao = findViewById(R.id.editDescricaoChamado);
        btnSalvar = findViewById(R.id.btnSalvarChamado);

        btnSalvar.setOnClickListener(v -> salvarChamado());
    }

    private void salvarChamado() {
        String titulo = editTitulo.getText().toString().trim();
        String descricao = editDescricao.getText().toString().trim();

        if (titulo.isEmpty() || descricao.isEmpty()) {
            Toast.makeText(this, "Preencha todos os campos", Toast.LENGTH_SHORT).show();
            return;
        }

        Map<String, Object> chamado = new HashMap<>();
        chamado.put("titulo", titulo);
        chamado.put("descricao", descricao);
        chamado.put("status", "Aberto"); // Status inicial

        db.collection("chamados")
                .add(chamado)
                .addOnSuccessListener(documentReference -> {
                    Toast.makeText(this, "Chamado salvo com sucesso!", Toast.LENGTH_SHORT).show();
                    finish(); // Fecha a tela e volta para a lista
                })
                .addOnFailureListener(e -> Toast.makeText(this, "Erro ao salvar chamado", Toast.LENGTH_SHORT).show());
    }
}
