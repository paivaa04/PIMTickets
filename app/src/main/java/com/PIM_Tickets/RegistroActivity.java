package com.PIM_Tickets;

import android.os.Bundle;
import android.util.Log;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.PIM_Tickets.dto.UsuarioCadastroDTO;
import com.PIM_Tickets.network.ApiClient;
import com.PIM_Tickets.network.ApiService;

import okhttp3.ResponseBody;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class RegistroActivity extends AppCompatActivity {

    private EditText editNomeCompleto, editUsuario, editEmailRegistro, editSenhaRegistro;
    private Button btnConfirmarRegistro;
    private ApiService apiService;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_registro);

        editNomeCompleto = findViewById(R.id.editNomeCompleto);
        editUsuario = findViewById(R.id.editUsuario);
        editEmailRegistro = findViewById(R.id.editEmailRegistro);
        editSenhaRegistro = findViewById(R.id.editSenhaRegistro);
        btnConfirmarRegistro = findViewById(R.id.btnConfirmarRegistro);

        // Inicializa o ApiService
        apiService = ApiClient.getClient().create(ApiService.class);

        btnConfirmarRegistro.setOnClickListener(v -> registrarNovoUsuario());
    }

    private void registrarNovoUsuario() {
        String nome = editNomeCompleto.getText().toString().trim();
        String usuario = editUsuario.getText().toString().trim();
        String email = editEmailRegistro.getText().toString().trim();
        String senha = editSenhaRegistro.getText().toString().trim();

        if (nome.isEmpty() || usuario.isEmpty() || email.isEmpty() || senha.isEmpty()) {
            Toast.makeText(this, "Por favor, preencha todos os campos.", Toast.LENGTH_SHORT).show();
            return;
        }

        // Por padrão, novos usuários são "Colaborador"
        String tipoUsuario = "2";

        // Cria o objeto DTO para enviar para a API
        UsuarioCadastroDTO novoUsuario = new UsuarioCadastroDTO(nome, email, usuario, senha, tipoUsuario);

        // Faz a chamada assíncrona para a API
        Call<ResponseBody> call = apiService.cadastrarUsuario(novoUsuario);
        call.enqueue(new Callback<ResponseBody>() {
            @Override
            public void onResponse(Call<ResponseBody> call, Response<ResponseBody> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(RegistroActivity.this, "Usuário cadastrado com sucesso!", Toast.LENGTH_LONG).show();
                    finish(); // Volta para a tela de login
                } else {
                    // Tenta ler a mensagem de erro do corpo da resposta
                    String erroMsg = "Ocorreu um erro no cadastro.";
                    try {
                        if (response.errorBody() != null) {
                            erroMsg = response.errorBody().string();
                        }
                    } catch (Exception e) {
                        Log.e("RegistroAPI", "Erro ao ler corpo do erro", e);
                    }
                    Toast.makeText(RegistroActivity.this, "Erro: " + erroMsg, Toast.LENGTH_LONG).show();
                }
            }

            @Override
            public void onFailure(Call<ResponseBody> call, Throwable t) {
                Log.e("RegistroAPI", "Falha na chamada de rede", t);
                Toast.makeText(RegistroActivity.this, "Falha na conexão: " + t.getMessage(), Toast.LENGTH_LONG).show();
            }
        });
    }
}
